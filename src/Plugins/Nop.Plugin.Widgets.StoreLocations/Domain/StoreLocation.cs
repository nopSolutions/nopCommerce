using Nop.Core;

namespace Nop.Plugin.Widgets.StoreLocations.Domain;

/// <summary>
/// Represents a store location (office / place where the stock is) shown on the map
/// </summary>
public class StoreLocation : BaseEntity
{
    /// <summary>
    /// Gets or sets a name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets an address (free text, shown as is)
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// Gets or sets a phone number
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// Gets or sets an email
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets opening hours
    /// </summary>
    public string OpeningHours { get; set; }

    /// <summary>
    /// Gets or sets a short description
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets a latitude
    /// </summary>
    public decimal Latitude { get; set; }

    /// <summary>
    /// Gets or sets a longitude
    /// </summary>
    public decimal Longitude { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the location is shown in the public store
    /// </summary>
    public bool Published { get; set; }

    /// <summary>
    /// Gets or sets a display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets a store identifier; 0 means all stores
    /// </summary>
    public int StoreId { get; set; }
}
