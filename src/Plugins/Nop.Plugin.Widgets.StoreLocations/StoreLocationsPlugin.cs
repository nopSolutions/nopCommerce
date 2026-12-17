using Nop.Core.Domain.Cms;
using Nop.Plugin.Widgets.StoreLocations.Components;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;

namespace Nop.Plugin.Widgets.StoreLocations;

/// <summary>
/// Shows a map with the store locations (offices / places where the stock is) on the Contact us page
/// </summary>
public class StoreLocationsPlugin : BasePlugin, IWidgetPlugin
{
    #region Fields

    protected readonly ILanguageService _languageService;
    protected readonly ILocalizationService _localizationService;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;
    protected readonly WidgetSettings _widgetSettings;

    #endregion

    #region Ctor

    public StoreLocationsPlugin(ILanguageService languageService,
        ILocalizationService localizationService,
        ISettingService settingService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings)
    {
        _languageService = languageService;
        _localizationService = localizationService;
        _settingService = settingService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets widget zones where this widget should be rendered
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the widget zones
    /// </returns>
    public Task<IList<string>> GetWidgetZonesAsync()
    {
        return Task.FromResult<IList<string>>(new List<string> { StoreLocationsDefaults.ContactUsBeforeTitleWidgetZone });
    }

    /// <summary>
    /// Gets a configuration page URL
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/StoreLocations/Configure";
    }

    /// <summary>
    /// Gets a type of a view component for displaying widget
    /// </summary>
    /// <param name="widgetZone">Name of the widget zone</param>
    /// <returns>View component type</returns>
    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(StoreLocationsViewComponent);
    }

    /// <summary>
    /// Install the plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task InstallAsync()
    {
        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(StoreLocationsDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(StoreLocationsDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.Widgets.StoreLocations.Title"] = "Our locations",
            ["Plugins.Widgets.StoreLocations.Subtitle"] = "Visit us or pick up your order at any of our offices.",
            ["Plugins.Widgets.StoreLocations.Directions"] = "Get directions",
            ["Plugins.Widgets.StoreLocations.AddNew"] = "Add a new location",
            ["Plugins.Widgets.StoreLocations.Instructions"] = "Locations listed here are shown on a map at the top of the Contact us page. Only published locations are shown; the map is hidden when there are none.",
            ["Plugins.Widgets.StoreLocations.Map.Hint"] = "Search for the address or click on the map to set the location. You can drag the marker to adjust it.",
            ["Plugins.Widgets.StoreLocations.Map.Search"] = "Search address",
            ["Plugins.Widgets.StoreLocations.Map.NotFound"] = "Address not found. Try adding the city and country, or click on the map.",
            ["Plugins.Widgets.StoreLocations.Fields.Name"] = "Name",
            ["Plugins.Widgets.StoreLocations.Fields.Name.Hint"] = "Name of the location, e.g. \"Buenos Aires office\".",
            ["Plugins.Widgets.StoreLocations.Fields.Name.Required"] = "Name is required",
            ["Plugins.Widgets.StoreLocations.Fields.Address"] = "Address",
            ["Plugins.Widgets.StoreLocations.Fields.Address.Hint"] = "Address shown to customers. It is also used to search the location on the map.",
            ["Plugins.Widgets.StoreLocations.Fields.Phone"] = "Phone",
            ["Plugins.Widgets.StoreLocations.Fields.Phone.Hint"] = "Phone number of the location (optional).",
            ["Plugins.Widgets.StoreLocations.Fields.Email"] = "Email",
            ["Plugins.Widgets.StoreLocations.Fields.Email.Hint"] = "Email of the location (optional).",
            ["Plugins.Widgets.StoreLocations.Fields.OpeningHours"] = "Opening hours",
            ["Plugins.Widgets.StoreLocations.Fields.OpeningHours.Hint"] = "Opening hours, e.g. \"Mon-Fri 9:00-18:00\" (optional).",
            ["Plugins.Widgets.StoreLocations.Fields.Description"] = "Description",
            ["Plugins.Widgets.StoreLocations.Fields.Description.Hint"] = "Short text shown under the address (optional).",
            ["Plugins.Widgets.StoreLocations.Fields.Latitude"] = "Latitude",
            ["Plugins.Widgets.StoreLocations.Fields.Latitude.Hint"] = "Latitude of the location. It is filled in from the map.",
            ["Plugins.Widgets.StoreLocations.Fields.Latitude.InvalidRange"] = "Latitude must be between -90 and 90",
            ["Plugins.Widgets.StoreLocations.Fields.Longitude"] = "Longitude",
            ["Plugins.Widgets.StoreLocations.Fields.Longitude.Hint"] = "Longitude of the location. It is filled in from the map.",
            ["Plugins.Widgets.StoreLocations.Fields.Longitude.InvalidRange"] = "Longitude must be between -180 and 180",
            ["Plugins.Widgets.StoreLocations.Fields.Location.Required"] = "Set the location on the map",
            ["Plugins.Widgets.StoreLocations.Fields.Published"] = "Published",
            ["Plugins.Widgets.StoreLocations.Fields.Published.Hint"] = "Check to show the location on the map.",
            ["Plugins.Widgets.StoreLocations.Fields.DisplayOrder"] = "Display order",
            ["Plugins.Widgets.StoreLocations.Fields.DisplayOrder.Hint"] = "Order of the location in the list. 1 is the first.",
            ["Plugins.Widgets.StoreLocations.Fields.Store"] = "Store",
            ["Plugins.Widgets.StoreLocations.Fields.Store.Hint"] = "Store where the location is shown."
        });

        var spanishResources = new Dictionary<string, string>
        {
            ["Plugins.Widgets.StoreLocations.Title"] = "Nuestras ubicaciones",
            ["Plugins.Widgets.StoreLocations.Subtitle"] = "Visitanos o retirá tu pedido en cualquiera de nuestras oficinas.",
            ["Plugins.Widgets.StoreLocations.Directions"] = "Cómo llegar",
            ["Plugins.Widgets.StoreLocations.AddNew"] = "Agregar ubicación",
            ["Plugins.Widgets.StoreLocations.Instructions"] = "Las ubicaciones de esta lista se muestran en un mapa arriba de la página Contáctenos. Solo se muestran las publicadas; si no hay ninguna, el mapa no aparece.",
            ["Plugins.Widgets.StoreLocations.Map.Hint"] = "Busque la dirección o haga clic en el mapa para fijar la ubicación. Puede arrastrar el marcador para ajustarla.",
            ["Plugins.Widgets.StoreLocations.Map.Search"] = "Buscar dirección",
            ["Plugins.Widgets.StoreLocations.Map.NotFound"] = "No se encontró la dirección. Agregue la ciudad y el país, o haga clic en el mapa.",
            ["Plugins.Widgets.StoreLocations.Fields.Name"] = "Nombre",
            ["Plugins.Widgets.StoreLocations.Fields.Name.Hint"] = "Nombre de la ubicación, por ejemplo \"Oficina Buenos Aires\".",
            ["Plugins.Widgets.StoreLocations.Fields.Name.Required"] = "El nombre es obligatorio",
            ["Plugins.Widgets.StoreLocations.Fields.Address"] = "Dirección",
            ["Plugins.Widgets.StoreLocations.Fields.Address.Hint"] = "Dirección que ven los clientes. También se usa para buscar la ubicación en el mapa.",
            ["Plugins.Widgets.StoreLocations.Fields.Phone"] = "Teléfono",
            ["Plugins.Widgets.StoreLocations.Fields.Phone.Hint"] = "Teléfono de la ubicación (opcional).",
            ["Plugins.Widgets.StoreLocations.Fields.Email"] = "Correo electrónico",
            ["Plugins.Widgets.StoreLocations.Fields.Email.Hint"] = "Correo electrónico de la ubicación (opcional).",
            ["Plugins.Widgets.StoreLocations.Fields.OpeningHours"] = "Horario de atención",
            ["Plugins.Widgets.StoreLocations.Fields.OpeningHours.Hint"] = "Horario, por ejemplo \"Lun a Vie 9:00 a 18:00\" (opcional).",
            ["Plugins.Widgets.StoreLocations.Fields.Description"] = "Descripción",
            ["Plugins.Widgets.StoreLocations.Fields.Description.Hint"] = "Texto breve que se muestra debajo de la dirección (opcional).",
            ["Plugins.Widgets.StoreLocations.Fields.Latitude"] = "Latitud",
            ["Plugins.Widgets.StoreLocations.Fields.Latitude.Hint"] = "Latitud de la ubicación. Se completa desde el mapa.",
            ["Plugins.Widgets.StoreLocations.Fields.Latitude.InvalidRange"] = "La latitud debe estar entre -90 y 90",
            ["Plugins.Widgets.StoreLocations.Fields.Longitude"] = "Longitud",
            ["Plugins.Widgets.StoreLocations.Fields.Longitude.Hint"] = "Longitud de la ubicación. Se completa desde el mapa.",
            ["Plugins.Widgets.StoreLocations.Fields.Longitude.InvalidRange"] = "La longitud debe estar entre -180 y 180",
            ["Plugins.Widgets.StoreLocations.Fields.Location.Required"] = "Fije la ubicación en el mapa",
            ["Plugins.Widgets.StoreLocations.Fields.Published"] = "Publicada",
            ["Plugins.Widgets.StoreLocations.Fields.Published.Hint"] = "Marque para mostrar la ubicación en el mapa.",
            ["Plugins.Widgets.StoreLocations.Fields.DisplayOrder"] = "Orden",
            ["Plugins.Widgets.StoreLocations.Fields.DisplayOrder.Hint"] = "Orden de la ubicación en la lista. 1 es la primera.",
            ["Plugins.Widgets.StoreLocations.Fields.Store"] = "Tienda",
            ["Plugins.Widgets.StoreLocations.Fields.Store.Hint"] = "Tienda en la que se muestra la ubicación."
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
        if (_widgetSettings.ActiveWidgetSystemNames.Contains(StoreLocationsDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(StoreLocationsDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Widgets.StoreLocations");

        await base.UninstallAsync();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
    /// </summary>
    public bool HideInWidgetList => false;

    #endregion
}
