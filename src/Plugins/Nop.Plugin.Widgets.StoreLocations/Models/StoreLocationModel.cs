using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Widgets.StoreLocations.Models;

/// <summary>
/// Represents a store location model (admin area)
/// </summary>
public record StoreLocationModel : BaseNopEntityModel
{
    public StoreLocationModel()
    {
        AvailableStores = new List<SelectListItem>();
        Published = true;
    }

    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Name")]
    public string Name { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Address")]
    public string Address { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Phone")]
    public string Phone { get; set; }

    [DataType(DataType.EmailAddress)]
    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Email")]
    public string Email { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.OpeningHours")]
    public string OpeningHours { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Description")]
    public string Description { get; set; }

    [UIHint("DecimalNullable")]
    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Latitude")]
    public decimal? Latitude { get; set; }

    [UIHint("DecimalNullable")]
    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Longitude")]
    public decimal? Longitude { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Published")]
    public bool Published { get; set; }

    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public List<SelectListItem> AvailableStores { get; set; }
    [NopResourceDisplayName("Plugins.Widgets.StoreLocations.Fields.Store")]
    public int StoreId { get; set; }
    public string StoreName { get; set; }
}
