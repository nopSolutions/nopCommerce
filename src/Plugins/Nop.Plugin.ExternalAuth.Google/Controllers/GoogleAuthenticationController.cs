using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nop.Core;
using Nop.Core.Http;
using Nop.Plugin.ExternalAuth.Google.Models;
using Nop.Services.Authentication.External;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ExternalAuth.Google.Controllers;

[AutoValidateAntiforgeryToken]
public class GoogleAuthenticationController : BasePluginController
{
    #region Fields

    protected readonly GoogleExternalAuthSettings _googleExternalAuthSettings;
    protected readonly IAuthenticationPluginManager _authenticationPluginManager;
    protected readonly ICustomerService _customerService;
    protected readonly IExternalAuthenticationService _externalAuthenticationService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IOptionsMonitorCache<GoogleOptions> _optionsCache;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;

    #endregion

    #region Ctor

    public GoogleAuthenticationController(GoogleExternalAuthSettings googleExternalAuthSettings,
        IAuthenticationPluginManager authenticationPluginManager,
        ICustomerService customerService,
        IExternalAuthenticationService externalAuthenticationService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IOptionsMonitorCache<GoogleOptions> optionsCache,
        ISettingService settingService,
        IStoreContext storeContext,
        IWorkContext workContext)
    {
        _googleExternalAuthSettings = googleExternalAuthSettings;
        _authenticationPluginManager = authenticationPluginManager;
        _customerService = customerService;
        _externalAuthenticationService = externalAuthenticationService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _optionsCache = optionsCache;
        _settingService = settingService;
        _storeContext = storeContext;
        _workContext = workContext;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Link the Google account to an existing customer with the same email, so that customer is signed in
    /// instead of getting the "email already registered, log in first" error. Only done when Google verified the email.
    /// </summary>
    /// <param name="parameters">External authentication parameters</param>
    /// <param name="principal">Google principal</param>
    protected virtual async Task AssociateExistingCustomerByEmailAsync(ExternalAuthenticationParameters parameters, ClaimsPrincipal principal)
    {
        if (string.IsNullOrEmpty(parameters.Email) ||
            !bool.TryParse(principal.FindFirst(GoogleAuthenticationDefaults.EmailVerifiedClaimType)?.Value, out var emailVerified) ||
            !emailVerified)
            return;

        //Google account already linked to some customer
        if (await _externalAuthenticationService.GetUserByExternalAuthenticationParametersAsync(parameters) != null)
            return;

        //someone is already logged in; the default flow links the account to them
        if (await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
            return;

        var customer = await _customerService.GetCustomerByEmailAsync(parameters.Email);
        if (customer == null || !customer.Active || customer.Deleted || !await _customerService.IsRegisteredAsync(customer))
            return;

        await _externalAuthenticationService.AssociateExternalAccountWithUserAsync(customer, parameters);
    }

    #endregion

    #region Methods

    [AuthorizeAdmin]
    [Area(AreaNames.ADMIN)]
    [CheckPermission(StandardPermission.Configuration.MANAGE_EXTERNAL_AUTHENTICATION_METHODS)]
    public IActionResult Configure()
    {
        var model = new ConfigurationModel
        {
            ClientId = _googleExternalAuthSettings.ClientId,
            ClientSecret = _googleExternalAuthSettings.ClientSecret
        };

        return View("~/Plugins/ExternalAuth.Google/Views/Configure.cshtml", model);
    }

    [HttpPost]
    [AuthorizeAdmin]
    [Area(AreaNames.ADMIN)]
    [CheckPermission(StandardPermission.Configuration.MANAGE_EXTERNAL_AUTHENTICATION_METHODS)]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!ModelState.IsValid)
            return Configure();

        //save settings
        _googleExternalAuthSettings.ClientId = model.ClientId?.Trim();
        _googleExternalAuthSettings.ClientSecret = model.ClientSecret?.Trim();
        await _settingService.SaveSettingAsync(_googleExternalAuthSettings);

        //clear Google authentication options cache
        _optionsCache.TryRemove(GoogleDefaults.AuthenticationScheme);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return Configure();
    }

    public async Task<IActionResult> Login(string returnUrl)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var methodIsAvailable = await _authenticationPluginManager
            .IsPluginActiveAsync(GoogleAuthenticationDefaults.SystemName, await _workContext.GetCurrentCustomerAsync(), store.Id);
        if (!methodIsAvailable)
            throw new NopException("Google authentication module cannot be loaded");

        if (string.IsNullOrEmpty(_googleExternalAuthSettings.ClientId) ||
            string.IsNullOrEmpty(_googleExternalAuthSettings.ClientSecret))
            throw new NopException("Google authentication module not configured");

        //configure login callback action
        var authenticationProperties = new AuthenticationProperties
        {
            RedirectUri = Url.Action("LoginCallback", "GoogleAuthentication", new { returnUrl = returnUrl })
        };
        authenticationProperties.SetString(GoogleAuthenticationDefaults.ErrorCallback, Url.RouteUrl(NopRouteNames.General.LOGIN, new { returnUrl }));

        return Challenge(authenticationProperties, GoogleDefaults.AuthenticationScheme);
    }

    public async Task<IActionResult> LoginCallback(string returnUrl)
    {
        //authenticate Google user
        var authenticateResult = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
        if (!authenticateResult.Succeeded || !authenticateResult.Principal.Claims.Any())
            return RedirectToRoute(NopRouteNames.General.LOGIN);

        //create external authentication parameters
        var authenticationParameters = new ExternalAuthenticationParameters
        {
            ProviderSystemName = GoogleAuthenticationDefaults.SystemName,
            AccessToken = await HttpContext.GetTokenAsync(GoogleDefaults.AuthenticationScheme, "access_token"),
            Email = authenticateResult.Principal.FindFirst(claim => claim.Type == ClaimTypes.Email)?.Value,
            ExternalIdentifier = authenticateResult.Principal.FindFirst(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value,
            ExternalDisplayIdentifier = authenticateResult.Principal.FindFirst(claim => claim.Type == ClaimTypes.Name)?.Value,
            Claims = authenticateResult.Principal.Claims.Select(claim => new ExternalAuthenticationClaim(claim.Type, claim.Value)).ToList()
        };

        await AssociateExistingCustomerByEmailAsync(authenticationParameters, authenticateResult.Principal);

        //authenticate Nop user
        return await _externalAuthenticationService.AuthenticateAsync(authenticationParameters, returnUrl);
    }

    #endregion
}
