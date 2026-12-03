using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core;

namespace Nop.Web.Framework.Mvc.Filters;

/// <summary>
/// Represents a filter attribute that validates request query params before executing an action
/// </summary>
public sealed class ValidateQueryParamsAttribute : TypeFilterAttribute
{
    #region Ctor

    /// <summary>
    /// Create instance of the filter attribute
    /// </summary>
    /// <param name="paramNames">Names of the query parameters to validate; leave empty to validate most common parameters: "btnId", "formId"</param>
    public ValidateQueryParamsAttribute(params string[] paramNames) : base(typeof(ValidateQueryParamsFilter))
    {
        Arguments = [paramNames];
    }

    #endregion

    #region Nested filter

    /// <summary>
    /// Represents a filter that validates request query params before executing an action
    /// </summary>
    private class ValidateQueryParamsFilter : IAsyncActionFilter
    {
        #region Fields

        private readonly string[] _paramNames;
        private readonly Regex _allowedQueryValueRegex;

        #endregion

        #region Ctor

        public ValidateQueryParamsFilter(string[] paramNames)
        {
            _paramNames = paramNames == null || paramNames.Length == 0 ? new[] { "btnId", "formId" } : paramNames;
            _allowedQueryValueRegex = new Regex("[a-zA-Z0-9\\-_]+", RegexOptions.Compiled);
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Called asynchronously before the action, after model binding is complete.
        /// </summary>
        /// <param name="context">A context for action filters</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        private void ValidateQueryParams(ActionExecutingContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            foreach (var paramName in _paramNames)
            {
                if (context.HttpContext.Request.Query.TryGetValue(paramName, out var value) && (string.IsNullOrEmpty(value) || _allowedQueryValueRegex.Count(value) != 1))
                    throw new NopException("Invalid query parameter value");
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called asynchronously before the action, after model binding is complete.
        /// </summary>
        /// <param name="context">A context for action filters</param>
        /// <param name="next">A delegate invoked to execute the next action filter or the action itself</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            ValidateQueryParams(context);

            if (context.Result == null)
                await next();
        }

        #endregion
    }

    #endregion
}