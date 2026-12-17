using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.Widgets.StoreLocations.Domain;
using Nop.Plugin.Widgets.StoreLocations.Models;
using Nop.Plugin.Widgets.StoreLocations.Services;
using Nop.Services.Localization;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.StoreLocations.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public class StoreLocationsController : BasePluginController
{
    #region Fields

    protected readonly ILocalizationService _localizationService;
    protected readonly IStoreLocationService _storeLocationService;
    protected readonly IStoreService _storeService;

    #endregion

    #region Ctor

    public StoreLocationsController(ILocalizationService localizationService,
        IStoreLocationService storeLocationService,
        IStoreService storeService)
    {
        _localizationService = localizationService;
        _storeLocationService = storeLocationService;
        _storeService = storeService;
    }

    #endregion

    #region Utilities

    protected virtual async Task PrepareAvailableStoresAsync(StoreLocationModel model)
    {
        model.AvailableStores.Add(new SelectListItem { Text = await _localizationService.GetResourceAsync("Admin.Configuration.Settings.StoreScope.AllStores"), Value = "0" });
        foreach (var store in await _storeService.GetAllStoresAsync())
            model.AvailableStores.Add(new SelectListItem { Text = store.Name, Value = store.Id.ToString(), Selected = store.Id == model.StoreId });
    }

    protected virtual void MapToEntity(StoreLocationModel model, StoreLocation location)
    {
        location.Name = model.Name?.Trim();
        location.Address = model.Address?.Trim();
        location.Phone = model.Phone?.Trim();
        location.Email = model.Email?.Trim();
        location.OpeningHours = model.OpeningHours?.Trim();
        location.Description = model.Description?.Trim();
        location.Latitude = model.Latitude ?? 0;
        location.Longitude = model.Longitude ?? 0;
        location.Published = model.Published;
        location.DisplayOrder = model.DisplayOrder;
        location.StoreId = model.StoreId;
    }

    #endregion

    #region Methods

    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public IActionResult Configure()
    {
        var model = new StoreLocationSearchModel();
        model.SetGridPageSize();

        return View($"{StoreLocationsDefaults.ViewsPath}Configure.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> List(StoreLocationSearchModel searchModel)
    {
        var locations = await _storeLocationService.GetAllStoreLocationsAsync(showHidden: true,
            pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

        var model = await new StoreLocationListModel().PrepareToGridAsync(searchModel, locations, () =>
        {
            return locations.SelectAwait(async location =>
            {
                var store = await _storeService.GetStoreByIdAsync(location.StoreId);

                return new StoreLocationModel
                {
                    Id = location.Id,
                    Name = location.Name,
                    Address = location.Address,
                    Phone = location.Phone,
                    Published = location.Published,
                    DisplayOrder = location.DisplayOrder,
                    StoreName = store?.Name
                                ?? (location.StoreId == 0 ? await _localizationService.GetResourceAsync("Admin.Configuration.Settings.StoreScope.AllStores") : string.Empty)
                };
            });
        });

        return Json(model);
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Create()
    {
        var model = new StoreLocationModel();
        await PrepareAvailableStoresAsync(model);

        return View($"{StoreLocationsDefaults.ViewsPath}Create.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Create(StoreLocationModel model)
    {
        if (ModelState.IsValid)
        {
            var location = new StoreLocation();
            MapToEntity(model, location);
            await _storeLocationService.InsertStoreLocationAsync(location);

            ViewBag.RefreshPage = true;
        }

        await PrepareAvailableStoresAsync(model);

        return View($"{StoreLocationsDefaults.ViewsPath}Create.cshtml", model);
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Edit(int id)
    {
        var location = await _storeLocationService.GetStoreLocationByIdAsync(id);
        if (location == null)
            return RedirectToAction("Configure");

        var model = new StoreLocationModel
        {
            Id = location.Id,
            Name = location.Name,
            Address = location.Address,
            Phone = location.Phone,
            Email = location.Email,
            OpeningHours = location.OpeningHours,
            Description = location.Description,
            Latitude = location.Latitude,
            Longitude = location.Longitude,
            Published = location.Published,
            DisplayOrder = location.DisplayOrder,
            StoreId = location.StoreId
        };
        await PrepareAvailableStoresAsync(model);

        return View($"{StoreLocationsDefaults.ViewsPath}Edit.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Edit(StoreLocationModel model)
    {
        var location = await _storeLocationService.GetStoreLocationByIdAsync(model.Id);
        if (location == null)
            return RedirectToAction("Configure");

        if (ModelState.IsValid)
        {
            MapToEntity(model, location);
            await _storeLocationService.UpdateStoreLocationAsync(location);

            ViewBag.RefreshPage = true;
        }

        await PrepareAvailableStoresAsync(model);

        return View($"{StoreLocationsDefaults.ViewsPath}Edit.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Delete(int id)
    {
        var location = await _storeLocationService.GetStoreLocationByIdAsync(id);
        if (location != null)
            await _storeLocationService.DeleteStoreLocationAsync(location);

        return new NullJsonResult();
    }

    #endregion
}
