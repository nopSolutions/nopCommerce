namespace Nop.Plugin.Widgets.StoreLocations;

/// <summary>
/// Represents plugin constants
/// </summary>
public class StoreLocationsDefaults
{
    /// <summary>
    /// Gets a plugin system name
    /// </summary>
    public static string SystemName => "Widgets.StoreLocations";

    /// <summary>
    /// Gets the widget zone rendered on the Contact us page before the page title (Antares customization of ContactUs.cshtml)
    /// </summary>
    public static string ContactUsBeforeTitleWidgetZone => "contactus_before_title";

    /// <summary>
    /// Gets the path of the plugin views
    /// </summary>
    public static string ViewsPath => "~/Plugins/Widgets.StoreLocations/Views/";
}
