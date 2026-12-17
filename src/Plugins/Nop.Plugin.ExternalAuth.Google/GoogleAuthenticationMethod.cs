using Nop.Plugin.ExternalAuth.Google.Components;
using Nop.Services.Authentication.External;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;

namespace Nop.Plugin.ExternalAuth.Google;

/// <summary>
/// Represents method for the authentication with Google account
/// </summary>
public class GoogleAuthenticationMethod : BasePlugin, IExternalAuthenticationMethod
{
    #region Fields

    protected readonly ILanguageService _languageService;
    protected readonly ILocalizationService _localizationService;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;

    #endregion

    #region Ctor

    public GoogleAuthenticationMethod(ILanguageService languageService,
        ILocalizationService localizationService,
        ISettingService settingService,
        IWebHelper webHelper)
    {
        _languageService = languageService;
        _localizationService = localizationService;
        _settingService = settingService;
        _webHelper = webHelper;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets a configuration page URL
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/GoogleAuthentication/Configure";
    }

    /// <summary>
    /// Gets a type of a view component for displaying plugin in public store
    /// </summary>
    /// <returns>View component type</returns>
    public Type GetPublicViewComponent()
    {
        return typeof(GoogleAuthenticationViewComponent);
    }

    /// <summary>
    /// Install the plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task InstallAsync()
    {
        //settings
        await _settingService.SaveSettingAsync(new GoogleExternalAuthSettings());

        //locales
        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.ExternalAuth.Google.ClientId"] = "Client ID",
            ["Plugins.ExternalAuth.Google.ClientId.Hint"] = "Enter your OAuth client ID here. You can find it on the Credentials page of the Google Cloud console.",
            ["Plugins.ExternalAuth.Google.ClientSecret"] = "Client secret",
            ["Plugins.ExternalAuth.Google.ClientSecret.Hint"] = "Enter your OAuth client secret here. You can find it on the Credentials page of the Google Cloud console.",
            ["Plugins.ExternalAuth.Google.SignIn"] = "Continue with Google",
            ["Plugins.ExternalAuth.Google.Instructions"] = "<p>To configure authentication with Google, please follow these steps:<br/><br/><ol><li>Open the <a href=\"https://console.cloud.google.com/apis/credentials\" target=\"_blank\">Google Cloud console</a> and select (or create) a project.</li><li>If asked, configure the <b>OAuth consent screen</b> (user type <b>External</b>, app name, support email).</li><li>Click <b>Create credentials</b> &gt; <b>OAuth client ID</b> and choose <b>Web application</b>.</li><li>Under <b>Authorized redirect URIs</b>, add \"{0:s}signin-google\".</li><li>Click <b>Create</b> and copy the <b>Client ID</b> and <b>Client secret</b> below.</li><li>Enable the method in <b>Configuration &gt; External authentication</b>.</li></ol><br/></p>"
        });

        var spanishResources = new Dictionary<string, string>
        {
            ["Plugins.ExternalAuth.Google.ClientId"] = "ID de cliente",
            ["Plugins.ExternalAuth.Google.ClientId.Hint"] = "Ingrese el ID de cliente OAuth. Lo encuentra en la página Credenciales de la consola de Google Cloud.",
            ["Plugins.ExternalAuth.Google.ClientSecret"] = "Secreto del cliente",
            ["Plugins.ExternalAuth.Google.ClientSecret.Hint"] = "Ingrese el secreto del cliente OAuth. Lo encuentra en la página Credenciales de la consola de Google Cloud.",
            ["Plugins.ExternalAuth.Google.SignIn"] = "Continuar con Google",
            ["Plugins.ExternalAuth.Google.Instructions"] = "<p>Para configurar el inicio de sesión con Google:<br/><br/><ol><li>Abra la <a href=\"https://console.cloud.google.com/apis/credentials\" target=\"_blank\">consola de Google Cloud</a> y seleccione (o cree) un proyecto.</li><li>Si se lo pide, configure la <b>pantalla de consentimiento de OAuth</b> (tipo de usuario <b>Externo</b>, nombre de la app, correo de asistencia).</li><li>Haga clic en <b>Crear credenciales</b> &gt; <b>ID de cliente de OAuth</b> y elija <b>Aplicación web</b>.</li><li>En <b>URIs de redireccionamiento autorizados</b>, agregue \"{0:s}signin-google\".</li><li>Haga clic en <b>Crear</b> y copie abajo el <b>ID de cliente</b> y el <b>Secreto del cliente</b>.</li><li>Active el método en <b>Configuración &gt; Autenticación externa</b>.</li></ol><br/></p>"
        };
        foreach (var language in await _languageService.GetAllLanguagesAsync(true))
        {
            if (string.Equals(language.UniqueSeoCode, "es", StringComparison.InvariantCultureIgnoreCase))
                await _localizationService.AddOrUpdateLocaleResourceAsync(spanishResources, language.Id);
        }

        await base.InstallAsync();
    }

    /// <summary>
    /// Uninstall the plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task UninstallAsync()
    {
        //settings
        await _settingService.DeleteSettingAsync<GoogleExternalAuthSettings>();

        //locales
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.ExternalAuth.Google");

        await base.UninstallAsync();
    }

    #endregion
}
