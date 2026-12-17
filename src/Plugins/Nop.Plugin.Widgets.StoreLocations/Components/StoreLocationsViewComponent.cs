using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Widgets.StoreLocations.Models;
using Nop.Plugin.Widgets.StoreLocations.Services;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Widgets.StoreLocations.Components;

/// <summary>
/// Represents the view component that shows the store locations map
/// </summary>
public class StoreLocationsViewComponent : NopViewComponent
{
    #region Fields

    protected readonly IStoreContext _storeContext;
    protected readonly IStoreLocationService _storeLocationService;

    #endregion

    #region Ctor

    public StoreLocationsViewComponent(IStoreContext storeContext,
        IStoreLocationService storeLocationService)
    {
        _storeContext = storeContext;
        _storeLocationService = storeLocationService;
    }

    #endregion

    #region Methods

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var locations = await _storeLocationService.GetAllStoreLocationsAsync(store.Id);
        if (!locations.Any())
            return Content(string.Empty);

        var model = new PublicInfoModel
        {
            Locations = locations.Select(location => new PublicInfoModel.LocationModel
            {
                Id = location.Id,
                Name = location.Name,
                Address = location.Address,
                Phone = location.Phone,
                Email = location.Email,
                OpeningHours = location.OpeningHours,
                Description = location.Description,
                Latitude = location.Latitude,
                Longitude = location.Longitude
            }).ToList()
        };

        return View($"{StoreLocationsDefaults.ViewsPath}PublicInfo.cshtml", model);
    }

    #endregion
}
