using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Reminders;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Reminders;
using Nop.Services.ScheduleTasks;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Areas.Admin.Models.Reminders;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Web.Areas.Admin.Controllers;

public partial class ReminderController : BaseAdminController
{
    #region Fields

    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IReminderModelFactory _reminderModelFactory;
    protected readonly IReminderService _reminderService;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;
    protected readonly IStoreService _storeService;
    protected readonly IScheduleTaskService _scheduleTaskService;

    #endregion

    #region Ctor

    public ReminderController(ILocalizationService localizationService,
        INotificationService notificationService,
        IReminderModelFactory reminderModelFactory,
        IReminderService reminderService,
        ISettingService settingService,
        IStoreContext storeContext,
        IStoreService storeService,
        IScheduleTaskService scheduleTaskService)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _reminderModelFactory = reminderModelFactory;
        _reminderService = reminderService;
        _settingService = settingService;
        _storeContext = storeContext;
        _storeService = storeService;
        _scheduleTaskService = scheduleTaskService;
    }

    #endregion

    #region Methods

    [CheckPermission(StandardPermission.Promotions.REMINDERS_MANAGE)]
    public virtual async Task<IActionResult> Index()
    {
        return View(await _reminderModelFactory.PrepareRemindersModelAsync());
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Promotions.REMINDERS_MANAGE)]
    public virtual async Task<IActionResult> Index(RemindersModel model)
    {
        if (ModelState.IsValid)
        {
            var storeId = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var reminderSettings = await _settingService.LoadSettingAsync<ReminderSettings>(storeId);

            reminderSettings.AbandonedCartEnabled = model.AbandonedCartEnabled;
            if (model.AbandonedCartEnabled)
                await updateFollowUpsAsync(model.AbandonedCartFollowUps);

            reminderSettings.PendingOrdersEnabled = model.PendingOrdersEnabled;
            if (model.PendingOrdersEnabled)
                await updateFollowUpsAsync(model.PendingOrdersFollowUps);

            reminderSettings.IncompleteRegistrationEnabled = model.IncompleteRegistrationEnabled;
            if (model.IncompleteRegistrationEnabled)
                await updateFollowUpsAsync(model.IncompleteRegistrationFollowUps);

            await _settingService.SaveSettingAsync(reminderSettings, settings => settings.AbandonedCartEnabled, clearCache: false);
            await _settingService.SaveSettingOverridablePerStoreAsync(reminderSettings, settings => settings.PendingOrdersEnabled, model.PendingOrdersEnabled_OverrideForStore, storeId, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(reminderSettings, settings => settings.IncompleteRegistrationEnabled, model.IncompleteRegistrationEnabled_OverrideForStore, storeId, false);
            await _settingService.ClearCacheAsync();

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Updated"));

            if (model.AbandonedCartEnabled && (await _storeService.GetAllStoresAsync()).Count > 1)
                _notificationService.WarningNotification(await _localizationService.GetResourceAsync("Admin.Promotions.Reminders.Warning.MultiStore"));

            async Task updateFollowUpsAsync(List<FollowUpModel> followUpModels)
            {
                foreach (var folowUp in followUpModels)
                    await _reminderService.UpdateFollowUpAsync(folowUp.Name, storeId, folowUp.Enabled, (int)folowUp.DelayBeforeSend, (MessageDelayPeriod)folowUp.DelayPeriodId);
            }
        }

        model = await _reminderModelFactory.PrepareRemindersModelAsync();

        return View(model);
    }

    [CheckPermission(StandardPermission.Promotions.REMINDERS_MANAGE)]
    public virtual async Task<IActionResult> ProcessAbandonedCartsTaskWarning(bool enabled)
    {
        if (!enabled)
            return Json(new { Result = string.Empty });

        var task = await _scheduleTaskService.GetTaskByTypeAsync(typeof(ProcessAbandonedCartsTask).FullName);

        if (task is null)
            return Json(new { Result = await _localizationService.GetResourceAsync("Admin.Promotions.Reminders.Warning.NotFound") });

        if (task.Enabled)
            return Json(new { Result = string.Empty });

        var locale = await _localizationService.GetResourceAsync("Admin.Promotions.Reminders.Warning.TaskDisabled");
        return Json(new { Result = string.Format(locale, Url.Action("List", "ScheduleTask"), task.Name) });
    }

    [CheckPermission(StandardPermission.Promotions.REMINDERS_MANAGE)]
    public virtual async Task<IActionResult> ProcessIncompleteRegistrationsTaskWarning(bool enabled)
    {
        if (!enabled)
            return Json(new { Result = string.Empty });

        var task = await _scheduleTaskService.GetTaskByTypeAsync(typeof(ProcessIncompleteRegistrationsTask).FullName);

        if (task is null)
            return Json(new { Result = await _localizationService.GetResourceAsync("Admin.Promotions.Reminders.Warning.NotFound") });

        if (task.Enabled)
            return Json(new { Result = string.Empty });

        var locale = await _localizationService.GetResourceAsync("Admin.Promotions.Reminders.Warning.TaskDisabled");

        return Json(new { Result = string.Format(locale, Url.Action("List", "ScheduleTask"), task.Name) });
    }

    [CheckPermission(StandardPermission.Promotions.REMINDERS_MANAGE)]
    public virtual async Task<IActionResult> ProcessPendingOrdersTaskWarning(bool enabled)
    {
        if (!enabled)
            return Json(new { Result = string.Empty });

        var task = await _scheduleTaskService.GetTaskByTypeAsync(typeof(ProcessPendingOrdersTask).FullName);

        if (task is null)
            return Json(new { Result = await _localizationService.GetResourceAsync("Admin.Promotions.Reminders.Warning.NotFound") });

        if (task.Enabled)
            return Json(new { Result = string.Empty });

        var locale = await _localizationService.GetResourceAsync("Admin.Promotions.Reminders.Warning.TaskDisabled");
        return Json(new { Result = string.Format(locale, Url.Action("List", "ScheduleTask"), task.Name) });
    }

    #endregion
}