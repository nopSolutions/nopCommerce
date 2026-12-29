using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;
using Nop.Core;
using Nop.Core.Infrastructure;
using Nop.Services.Helpers;
using Nop.Services.Security;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Helpers;

[TestFixture]
public class TestUserAgentHelper : BaseNopTest
{
    [Test]
    [Ignore("Not a test, used for profiling.")]
    public void Profile()
    {
        var httpContextAccessor = GetService<IHttpContextAccessor>();
        var encryptionService = GetService<IEncryptionService>();
        var userAgentHelper = GetService<IUserAgentHelper>();

        var old = new OldUserAgentHelper(httpContextAccessor);

        //initialize the BrowscapXmlHelper
        userAgentHelper.IsSearchEngine();

        const int loopNumber = 100000;

        //randomly generate user agent strings to test the performance of the old and new implementations
        //use the length more than 10000 to test the attack scenario when the cache is full and the least accessed item needs to be removed
        var keys = new string[7000];

        for (var i = 0; i < keys.Length; i++)
            keys[i] = encryptionService.CreateSaltKey(512);
        
        Console.WriteLine("Old implementation:");
        TestHelper.ProfileAction(() =>
        {
            for (var i = 0; i < loopNumber; i++)
            {
                httpContextAccessor.HttpContext.Request.Headers[HeaderNames.UserAgent] =
                    keys[CommonHelper.GenerateRandomInteger(0, keys.Length - 1)];
                old.IsSearchEngine();
            }
        });

        Console.WriteLine("New implementation:");
        TestHelper.ProfileAction(() =>
        {
            for (var i = 0; i < loopNumber; i++)
            {
                httpContextAccessor.HttpContext.Request.Headers[HeaderNames.UserAgent] =
                    keys[CommonHelper.GenerateRandomInteger(0, keys.Length - 1)];
                userAgentHelper.IsSearchEngine();
            }
        });
    }

    #region Nested class

    protected class OldUserAgentHelper
    {
        #region Fields

        protected readonly IHttpContextAccessor _httpContextAccessor;

        #endregion

        #region Ctor

        public OldUserAgentHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get a value indicating whether the request is made by search engine (web crawler)
        /// </summary>
        /// <returns>Result</returns>
        public virtual bool IsSearchEngine()
        {
            if (_httpContextAccessor?.HttpContext == null)
                return false;

            //we put required logic in try-catch block
            //more info: https://www.nopcommerce.com/boards/topic/17711/unhandled-exception-request-is-not-available-in-this-context
            try
            {
                var browscapXmlHelper = Singleton<BrowscapXmlHelper>.Instance;

                //we cannot load parser
                if (browscapXmlHelper == null)
                    return false;

                var userAgent = _httpContextAccessor.HttpContext.Request.Headers[HeaderNames.UserAgent];
                return !string.IsNullOrWhiteSpace(userAgent) && browscapXmlHelper.IsCrawler(userAgent);
            }
            catch
            {
                // ignored
            }

            return false;
        }

        #endregion
    }

    #endregion
}
