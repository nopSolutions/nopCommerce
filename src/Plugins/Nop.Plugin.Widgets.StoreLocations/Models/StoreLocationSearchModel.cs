using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.StoreLocations.Models;

/// <summary>
/// Represents a store location search model
/// </summary>
public record StoreLocationSearchModel : BaseSearchModel;

/// <summary>
/// Represents a store location list model
/// </summary>
public record StoreLocationListModel : BasePagedListModel<StoreLocationModel>;
