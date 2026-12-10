using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Configuration;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Security;
using Nop.Core.Domain.Seo;
using Nop.Core.Events;
using Nop.Core.Http;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.ArtificialIntelligence;
using Nop.Services.Authentication.External;
using Nop.Services.Authentication.MultiFactor;
using Nop.Services.Blogs;
using Nop.Services.Catalog;
using Nop.Services.Cms;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Events;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Pickup;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Services.Topics;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Models.Blogs;
using Nop.Web.Areas.Admin.Models.Catalog;
using Nop.Web.Areas.Admin.Models.Common;
using Nop.Web.Areas.Admin.Models.Localization;
using Nop.Web.Areas.Admin.Models.Topics;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Framework.Security;
using ILogger = Nop.Services.Logging.ILogger;

namespace Nop.Web.Areas.Admin.Factories;

/// <summary>
/// Represents common models factory implementation
/// </summary>
public partial class CommonModelFactory : ICommonModelFactory
{
    #region Fields

    protected readonly AppSettings _appSettings;
    protected readonly CatalogSettings _catalogSettings;
    protected readonly CurrencySettings _currencySettings;
    protected readonly IAiRecommendationPluginManager _aiRecommendationPluginManager;
    protected readonly IAuthenticationPluginManager _authenticationPluginManager;
    protected readonly IBaseAdminModelFactory _baseAdminModelFactory;
    protected readonly IBlogService _blogService;
    protected readonly ICategoryService _categoryService;
    protected readonly ICurrencyService _currencyService;
    protected readonly ICustomerService _customerService;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly IEventPublisher _eventPublisher;
    protected readonly IExchangeRatePluginManager _exchangeRatePluginManager;
    protected readonly IHttpClientFactory _httpClientFactory;
    protected readonly IHttpContextAccessor _httpContextAccessor;
    protected readonly ILanguageService _languageService;
    protected readonly ILocalizationService _localizationService;
    protected readonly ILogger _logger;
    protected readonly IMaintenanceService _maintenanceService;
    protected readonly IManufacturerService _manufacturerService;
    protected readonly IMeasureService _measureService;
    protected readonly IMultiFactorAuthenticationPluginManager _multiFactorAuthenticationPluginManager;
    protected readonly INopDataProvider _dataProvider;
    protected readonly INopFileProvider _fileProvider;
    protected readonly INopUrlHelper _nopUrlHelper;
    protected readonly IOrderService _orderService;
    protected readonly IPaymentPluginManager _paymentPluginManager;
    protected readonly IPickupPluginManager _pickupPluginManager;
    protected readonly IPluginService _pluginService;
    protected readonly IProductService _productService;
    protected readonly IReturnRequestService _returnRequestService;
    protected readonly ISearchTermService _searchTermService;
    protected readonly IServiceCollection _serviceCollection;
    protected readonly IShippingPluginManager _shippingPluginManager;
    protected readonly ISmsPluginManager _smsPluginManager;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly IStoreContext _storeContext;
    protected readonly IStoreService _storeService;
    protected readonly ITaxPluginManager _taxPluginManager;
    protected readonly IThumbService _thumbService;
    protected readonly ITopicService _topicService;
    protected readonly IUrlRecordService _urlRecordService;
    protected readonly IWebHelper _webHelper;
    protected readonly IWidgetPluginManager _widgetPluginManager;
    protected readonly IWorkContext _workContext;
    protected readonly LinkGenerator _linkGenerator;
    protected readonly MeasureSettings _measureSettings;
    protected readonly NopHttpClient _nopHttpClient;
    protected readonly ProxySettings _proxySettings;

    #endregion

    #region Ctor

    public CommonModelFactory(AppSettings appSettings,
        CatalogSettings catalogSettings,
        CurrencySettings currencySettings,
        IAiRecommendationPluginManager aiRecommendationPluginManager,
        IAuthenticationPluginManager authenticationPluginManager,
        IBaseAdminModelFactory baseAdminModelFactory,
        IBlogService blogService,
        ICategoryService categoryService,
        ICurrencyService currencyService,
        ICustomerService customerService,
        IDateTimeHelper dateTimeHelper,
        IEventPublisher eventPublisher,
        IExchangeRatePluginManager exchangeRatePluginManager,
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor,
        ILanguageService languageService,
        ILocalizationService localizationService,
        ILogger logger,
        IMaintenanceService maintenanceService,
        IManufacturerService manufacturerService,
        IMeasureService measureService,
        IMultiFactorAuthenticationPluginManager multiFactorAuthenticationPluginManager,
        INopDataProvider dataProvider,
        INopFileProvider fileProvider,
        INopUrlHelper nopUrlHelper,
        IOrderService orderService,
        IPaymentPluginManager paymentPluginManager,
        IPickupPluginManager pickupPluginManager,
        IPluginService pluginService,
        IProductService productService,
        IReturnRequestService returnRequestService,
        ISearchTermService searchTermService,
        IServiceCollection serviceCollection,
        IShippingPluginManager shippingPluginManager,
        ISmsPluginManager smsPluginManager,
        IStaticCacheManager staticCacheManager,
        IStoreContext storeContext,
        IStoreService storeService,
        ITaxPluginManager taxPluginManager,
        IThumbService thumbService,
        ITopicService topicService,
        IUrlRecordService urlRecordService,
        IWebHelper webHelper,
        IWidgetPluginManager widgetPluginManager,
        IWorkContext workContext,
        LinkGenerator linkGenerator,
        MeasureSettings measureSettings,
        NopHttpClient nopHttpClient,
        ProxySettings proxySettings)
    {
        _appSettings = appSettings;
        _catalogSettings = catalogSettings;
        _currencySettings = currencySettings;
        _aiRecommendationPluginManager = aiRecommendationPluginManager;
        _authenticationPluginManager = authenticationPluginManager;
        _baseAdminModelFactory = baseAdminModelFactory;
        _blogService = blogService;
        _categoryService = categoryService;
        _currencyService = currencyService;
        _customerService = customerService;
        _eventPublisher = eventPublisher;
        _dataProvider = dataProvider;
        _dateTimeHelper = dateTimeHelper;
        _exchangeRatePluginManager = exchangeRatePluginManager;
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
        _languageService = languageService;
        _localizationService = localizationService;
        _logger = logger;
        _maintenanceService = maintenanceService;
        _manufacturerService = manufacturerService;
        _measureService = measureService;
        _multiFactorAuthenticationPluginManager = multiFactorAuthenticationPluginManager;
        _fileProvider = fileProvider;
        _nopUrlHelper = nopUrlHelper;
        _orderService = orderService;
        _paymentPluginManager = paymentPluginManager;
        _pickupPluginManager = pickupPluginManager;
        _pluginService = pluginService;
        _productService = productService;
        _returnRequestService = returnRequestService;
        _searchTermService = searchTermService;
        _serviceCollection = serviceCollection;
        _shippingPluginManager = shippingPluginManager;
        _smsPluginManager = smsPluginManager;
        _staticCacheManager = staticCacheManager;
        _storeContext = storeContext;
        _storeService = storeService;
        _taxPluginManager = taxPluginManager;
        _thumbService = thumbService;
        _topicService = topicService;
        _urlRecordService = urlRecordService;
        _webHelper = webHelper;
        _widgetPluginManager = widgetPluginManager;
        _workContext = workContext;
        _linkGenerator = linkGenerator;
        _measureSettings = measureSettings;
        _nopHttpClient = nopHttpClient;
        _proxySettings = proxySettings;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Prepare store URL warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareStoreUrlWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //check whether current store URL matches the store configured URL
        var store = await _storeContext.GetCurrentStoreAsync();
        var currentStoreUrl = store.Url;
        if (!string.IsNullOrEmpty(currentStoreUrl) &&
            (currentStoreUrl.Equals(_webHelper.GetStoreLocation(false), StringComparison.InvariantCultureIgnoreCase) ||
             currentStoreUrl.Equals(_webHelper.GetStoreLocation(true), StringComparison.InvariantCultureIgnoreCase)))
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Pass,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.URL.Match")
            });
            return;
        }

        models.Add(new SystemWarningModel
        {
            Level = SystemWarningLevel.Fail,
            Text = string.Format(await _localizationService.GetResourceAsync("Admin.System.Warnings.URL.NoMatch"),
                currentStoreUrl, _webHelper.GetStoreLocation(false))
        });
    }

    /// <summary>
    /// Prepare recommendations/warnings model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareRecommendationsModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        var recommendations = new List<string>();
        try
        {
            var text = await _nopHttpClient.GetRecommendationsAsync();
            recommendations = JsonConvert.DeserializeObject<List<string>>(text);
        }
        catch { }

        foreach (var recommendation in recommendations ?? new())
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Recommendation,
                Text = recommendation,
                DontEncode = true
            });
        }
    }

    /// <summary>
    /// Prepare primary exchange rate currency warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareExchangeRateCurrencyWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //check whether primary exchange rate currency set
        var primaryExchangeRateCurrency = await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryExchangeRateCurrencyId);
        if (primaryExchangeRateCurrency == null)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.ExchangeCurrency.NotSet")
            });
            return;
        }

        models.Add(new SystemWarningModel
        {
            Level = SystemWarningLevel.Pass,
            Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.ExchangeCurrency.Set")
        });

        //check whether primary exchange rate currency rate configured
        if (primaryExchangeRateCurrency.Rate != 1)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.ExchangeCurrency.Rate1")
            });
        }
    }

    /// <summary>
    /// Prepare primary store currency warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PreparePrimaryStoreCurrencyWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //check whether primary store currency set
        var primaryStoreCurrency = await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryStoreCurrencyId);
        if (primaryStoreCurrency == null)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.PrimaryCurrency.NotSet")
            });
            return;
        }

        models.Add(new SystemWarningModel
        {
            Level = SystemWarningLevel.Pass,
            Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.PrimaryCurrency.Set")
        });
    }

    /// <summary>
    /// Prepare base weight warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareBaseWeightWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //check whether base measure weight set
        var baseWeight = await _measureService.GetMeasureWeightByIdAsync(_measureSettings.BaseWeightId);
        if (baseWeight == null)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.DefaultWeight.NotSet")
            });
            return;
        }

        models.Add(new SystemWarningModel
        {
            Level = SystemWarningLevel.Pass,
            Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.DefaultWeight.Set")
        });

        //check whether base measure weight ratio configured
        if (baseWeight.Ratio != 1)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.DefaultWeight.Ratio1")
            });
        }
    }

    /// <summary>
    /// Prepare base dimension warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareBaseDimensionWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //check whether base measure dimension set
        var baseDimension = await _measureService.GetMeasureDimensionByIdAsync(_measureSettings.BaseDimensionId);
        if (baseDimension == null)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.DefaultDimension.NotSet")
            });
            return;
        }

        models.Add(new SystemWarningModel
        {
            Level = SystemWarningLevel.Pass,
            Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.DefaultDimension.Set")
        });

        //check whether base measure dimension ratio configured
        if (baseDimension.Ratio != 1)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.DefaultDimension.Ratio1")
            });
        }
    }

    /// <summary>
    /// Prepare payment methods warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PreparePaymentMethodsWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //check whether payment methods activated
        if ((await _paymentPluginManager.LoadAllPluginsAsync()).Any())
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Pass,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.PaymentMethods.OK")
            });
            return;
        }

        models.Add(new SystemWarningModel
        {
            Level = SystemWarningLevel.Fail,
            Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.PaymentMethods.NoActive")
        });
    }

    /// <summary>
    /// Prepare performance settings warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PreparePerformanceSettingsWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //check whether "IgnoreStoreLimitations" setting disabled
        if (!_catalogSettings.IgnoreStoreLimitations && (await _storeService.GetAllStoresAsync()).Count == 1)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Recommendation,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.Performance.IgnoreStoreLimitations")
            });
        }

        //check whether "IgnoreAcl" setting disabled
        if (!_catalogSettings.IgnoreAcl)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Recommendation,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.Performance.IgnoreAcl")
            });
        }
    }

    /// <summary>
    /// Prepare file permissions warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareFilePermissionsWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        var dirPermissionsOk = true;
        var dirsToCheck = _fileProvider.GetDirectoriesWrite();
        foreach (var dir in dirsToCheck)
        {
            if (_fileProvider.CheckPermissions(dir, false, true, true, false))
                continue;

            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Warning,
                Text = string.Format(await _localizationService.GetResourceAsync("Admin.System.Warnings.DirectoryPermission.Wrong"),
                    CurrentOSUser.FullName, dir)
            });
            dirPermissionsOk = false;
        }

        if (dirPermissionsOk)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Pass,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.DirectoryPermission.OK")
            });
        }

        var filePermissionsOk = true;
        var filesToCheck = _fileProvider.GetFilesWrite();
        foreach (var file in filesToCheck)
        {
            if (_fileProvider.CheckPermissions(file, false, true, true, true))
                continue;

            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Warning,
                Text = string.Format(await _localizationService.GetResourceAsync("Admin.System.Warnings.FilePermission.Wrong"),
                    CurrentOSUser.FullName, file)
            });
            filePermissionsOk = false;
        }

        if (filePermissionsOk)
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Pass,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.FilePermission.OK")
            });
        }
    }

    /// <summary>
    /// Prepare backup file search model
    /// </summary>
    /// <param name="searchModel">Backup file search model</param>
    /// <returns>Backup file search model</returns>
    protected virtual BackupFileSearchModel PrepareBackupFileSearchModel(BackupFileSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //prepare page parameters
        searchModel.SetGridPageSize();

        return searchModel;
    }

    /// <summary>
    /// Prepare delete thumb files model
    /// </summary>
    /// <param name="model">Delete thumb files model</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareDeleteThumbFilesModelAsync(MaintenanceModel.DeleteThumbFilesModel model)
    {
        if (_thumbService is not ThumbService thumbService)
        {
            model.IsDeleteThumbsSupported = false;
            return;
        }

        var (filesCount, filesSize) = await thumbService.GetThumbsInfoAsync();

        model.IsDeleteThumbsSupported = true;
        model.FilesCountText = string.Format(await _localizationService.GetResourceAsync("Admin.System.Maintenance.DeleteThumbFiles.FilesCount"), filesCount);
        model.FilesSizeText = string.Format(await _localizationService.GetResourceAsync("Admin.System.Maintenance.DeleteThumbFiles.FilesSize"), Math.Round(filesSize / 1024M / 1024M, 2));
    }

    /// <summary>
    /// Prepare plugins which try to override the same interface warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PreparePluginsOverrideSameInterfaceWarningModelAsync(IList<SystemWarningModel> models)
    {
        //check whether there are different plugins which try to override the same interface
        var baseLibraries = new[] { "Nop.Core", "Nop.Data", "Nop.Services", "Nop.Web", "Nop.Web.Framework" };
        var overridenServices = _serviceCollection.Where(p =>
                p.ServiceType.FullName != null &&
                p.ServiceType.FullName.StartsWith("Nop.", StringComparison.InvariantCulture) &&
                !p.ServiceType.FullName.StartsWith(
                    typeof(IConsumer<>).FullName?.Replace("~1", string.Empty) ?? string.Empty,
                    StringComparison.InvariantCulture)).Select(p =>
                KeyValuePair.Create(p.ServiceType.FullName, p.ImplementationType?.Assembly.GetName().Name))
            .Where(p => baseLibraries.All(library =>
                !p.Value?.StartsWith(library, StringComparison.InvariantCultureIgnoreCase) ?? false))
            .GroupBy(p => p.Key, p => p.Value)
            .Where(p => p.Count() > 1)
            .ToDictionary(p => p.Key, p => p.ToList());

        foreach (var overridenService in overridenServices)
        {
            var assemblies = overridenService.Value
                .Aggregate("", (current, all) => all + ", " + current).TrimEnd(',', ' ');

            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Warning,
                Text = string.Format(await _localizationService.GetResourceAsync("Admin.System.Warnings.PluginsOverrideSameService"), overridenService.Key, assemblies)
            });
        }
    }

    /// <summary>
    /// Prepare plugins collision of loaded assembly warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PreparePluginsCollisionsWarningModelAsync(IList<SystemWarningModel> models)
    {
        var assemblyCollisions = _pluginService.GetAssemblyCollisions();

        if (assemblyCollisions.Any())
        {
            var warningFormat = await _localizationService
                .GetResourceAsync("Admin.System.Warnings.PluginRequiredAssembly");

            //check whether there are any collision of loaded assembly
            foreach (var assembly in _pluginService.GetAssemblyCollisions())
            {
                //get plugin references message
                var message = assembly.Collisions
                    .Select(item => string.Format(warningFormat, item.PluginName, item.AssemblyVersion))
                    .Aggregate("", (current, all) => all + ", " + current).TrimEnd(',', ' ');

                models.Add(new SystemWarningModel
                {
                    Level = SystemWarningLevel.Warning,
                    Text = string.Format(
                        await _localizationService.GetResourceAsync("Admin.System.Warnings.AssemblyHasCollision"),
                        assembly.ShortName, assembly.AssemblyInMemory, message)
                });
            }
        }
    }

    /// <summary>
    /// Prepare incompatible plugins warning model 
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareIncompatibleWarningModelAsync(IList<SystemWarningModel> models)
    {
        foreach (var incompatiblePlugin in _pluginService.GetIncompatiblePlugins())
        {
            string warning;

            switch (incompatiblePlugin.Value)
            {
                case PluginIncompatibleType.MainAssemblyNotFound:
                    warning = string.Format(
                        await _localizationService.GetResourceAsync("Admin.System.Warnings.PluginMainAssemblyNotFound"),
                        incompatiblePlugin.Key);
                    break;
                case PluginIncompatibleType.NotCompatibleWithCurrentVersion:
                    warning = string.Format(
                        await _localizationService.GetResourceAsync("Admin.System.Warnings.PluginNotCompatibleWithCurrentVersion"),
                        incompatiblePlugin.Key);
                    break;
                default:
                    continue;
            }

            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Warning,
                Text = warning
            });
        }
    }

    /// <summary>
    /// Prepare plugins installed warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PreparePluginsInstalledWarningModelAsync(IList<SystemWarningModel> models)
    {
        var plugins = await _pluginService.GetPluginDescriptorsAsync<IPlugin>(LoadPluginsMode.NotInstalledOnly);

        var notInstalled = plugins.Select(p => p.FriendlyName).ToList();

        if (!notInstalled.Any())
            return;

        models.Add(new SystemWarningModel
        {
            Level = SystemWarningLevel.Warning,
            DontEncode = true,
            Text = $"{await _localizationService.GetResourceAsync("Admin.System.Warnings.PluginNotInstalled")}: {string.Join(", ", notInstalled)}. {await _localizationService.GetResourceAsync("Admin.System.Warnings.PluginNotInstalled.HelpText")}"
        });
    }

    /// <summary>
    /// Prepare plugins enabled warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PreparePluginsEnabledWarningModelAsync(IList<SystemWarningModel> models)
    {
        var plugins = await _pluginService.GetPluginsAsync<IPlugin>();

        var notEnabled = new List<string>();
        var notEnabledSystemNames = new List<string>();

        foreach (var plugin in plugins)
        {
            var isEnabled = true;

            switch (plugin)
            {
                case IPaymentMethod paymentMethod:
                    isEnabled = _paymentPluginManager.IsPluginActive(paymentMethod);
                    break;

                case IShippingRateComputationMethod shippingRateComputationMethod:
                    isEnabled = _shippingPluginManager.IsPluginActive(shippingRateComputationMethod);
                    break;

                case IPickupPointProvider pickupPointProvider:
                    isEnabled = _pickupPluginManager.IsPluginActive(pickupPointProvider);
                    break;

                case ITaxProvider taxProvider:
                    isEnabled = _taxPluginManager.IsPluginActive(taxProvider);
                    break;

                case IExternalAuthenticationMethod externalAuthenticationMethod:
                    isEnabled = _authenticationPluginManager.IsPluginActive(externalAuthenticationMethod);
                    break;

                case IMultiFactorAuthenticationMethod multiFactorAuthenticationMethod:
                    isEnabled = _multiFactorAuthenticationPluginManager.IsPluginActive(multiFactorAuthenticationMethod);
                    break;

                case IWidgetPlugin widgetPlugin:
                    isEnabled = _widgetPluginManager.IsPluginActive(widgetPlugin);
                    break;

                case IExchangeRateProvider exchangeRateProvider:
                    isEnabled = _exchangeRatePluginManager.IsPluginActive(exchangeRateProvider);
                    break;

                case ISmsProvider smsProvider:
                    isEnabled = _smsPluginManager.IsPluginActive(smsProvider);
                    break;

                case IAiRecommendationPlugin aiRecommendationPlugin:
                    isEnabled = _aiRecommendationPluginManager.IsPluginActive(aiRecommendationPlugin);
                    break;
            }

            if (isEnabled)
                continue;

            notEnabled.Add(plugin.PluginDescriptor.FriendlyName);
            notEnabledSystemNames.Add(plugin.PluginDescriptor.SystemName);
        }

        if (notEnabled.Any())
        {
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Warning,
                DontEncode = true,
                Text = $"{await _localizationService.GetResourceAsync("Admin.System.Warnings.PluginNotEnabled")}: {string.Join(", ", notEnabled)} (<a id=\"delete-unused-plugins\" href=\"{_linkGenerator.GetPathByAction(_httpContextAccessor.HttpContext, "UninstallAndDeleteUnusedPlugins", "Plugin", new { names = notEnabledSystemNames.ToArray() })}\">{await _localizationService.GetResourceAsync("Admin.System.Warnings.PluginNotEnabled.AutoFixAndRestart")}</a>)"
            });
        }
    }

    /// <summary>
    /// Retrieves the latest available nopCommerce version identifier from the remote release information source
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the string containing the latest nopCommerce version identifier if available; otherwise, null.
    /// </returns>
    protected virtual async Task<string> GetNopLatestVersionAsync()
    {
        var latestReleaseInfo = await _staticCacheManager.GetAsync(NopCommonDefaults.LatestReleaseInfoCacheKey,
            async () =>
            {
                try
                {
                    var client = _httpClientFactory.CreateClient(NopHttpDefaults.DefaultHttpClient);
                    client.BaseAddress = new Uri(NopCommonDefaults.LatestReleaseInfoUrl);
                    client.DefaultRequestHeaders.Add(HeaderNames.UserAgent,
                        $"nopCommerce-{NopVersion.CURRENT_VERSION}");
                    client.Timeout = TimeSpan.FromSeconds(NopCommonDefaults.GitHubRequestTimeout);

                    var response = await client.GetAsync(string.Empty);

                    return response.IsSuccessStatusCode
                        ? JsonConvert.DeserializeAnonymousType(await response.Content.ReadAsStringAsync(),
                            new { Name = $"release-{NopVersion.FULL_VERSION}" })
                        : null;
                }
                catch
                {
                    //ignore
                }

                return null;
            });

        return string.IsNullOrEmpty(latestReleaseInfo?.Name) ? null : latestReleaseInfo.Name.Replace("release-", string.Empty);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Prepare system info model
    /// </summary>
    /// <param name="model">System info model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the system info model
    /// </returns>
    public virtual async Task<SystemInfoModel> PrepareSystemInfoModelAsync(SystemInfoModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        model.NopVersion = NopVersion.FULL_VERSION;
        model.ServerTimeZone = TimeZoneInfo.Local.StandardName;
        model.ServerLocalTime = DateTime.Now;
        model.UtcTime = DateTime.UtcNow;
        model.CurrentUserTime = await _dateTimeHelper.ConvertToUserTimeAsync(DateTime.Now);
        model.UsedMemory = Math.Round((GC.GetTotalMemory(false) / 1024.0f / 1024.0f), 2);
        model.HttpHost = _httpContextAccessor.HttpContext.Request.Headers[HeaderNames.Host];

        //ensure no exception is thrown
        try
        {
            model.DatabaseCollation = await _dataProvider.GetDataBaseCollationAsync();
            model.OperatingSystem = Environment.OSVersion.VersionString;
            model.AspNetInfo = RuntimeInformation.FrameworkDescription;
            model.IsFullTrust = AppDomain.CurrentDomain.IsFullyTrusted;
        }
        catch
        {
            // ignored
        }

        foreach (var header in _httpContextAccessor.HttpContext.Request.Headers)
        {
            if (header.Key != HeaderNames.Cookie)
            {
                model.Headers.Add(new SystemInfoModel.HeaderModel
                {
                    Name = header.Key,
                    Value = header.Value
                });
            }
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var loadedAssemblyModel = new SystemInfoModel.LoadedAssembly
            {
                FullName = assembly.FullName
            };

            //ensure no exception is thrown
            try
            {
                loadedAssemblyModel.Location = assembly.IsDynamic ? null : assembly.Location;
                loadedAssemblyModel.IsDebug = assembly.GetCustomAttributes(typeof(DebuggableAttribute), false)
                    .FirstOrDefault() is DebuggableAttribute attribute && attribute.IsJITOptimizerDisabled;

                //https://stackoverflow.com/questions/2050396/getting-the-date-of-a-net-assembly
                //we use a simple method because the more Jeff Atwood's solution doesn't work anymore 
                //more info at https://blog.codinghorror.com/determining-build-date-the-hard-way/
                loadedAssemblyModel.BuildDate = assembly.IsDynamic ? null : (DateTime?)TimeZoneInfo.ConvertTimeFromUtc(_fileProvider.GetLastWriteTimeUtc(assembly.Location), TimeZoneInfo.Local);

            }
            catch
            {
                // ignored
            }

            model.LoadedAssemblies.Add(loadedAssemblyModel);
        }

        var currentStaticCacheManagerName = _staticCacheManager.GetType().Name;

        if (_appSettings.Get<DistributedCacheConfig>().Enabled)
        {
            currentStaticCacheManagerName +=
                $"({await _localizationService.GetLocalizedEnumAsync(_appSettings.Get<DistributedCacheConfig>().DistributedCacheType)})";
        }

        model.CurrentStaticCacheManager = currentStaticCacheManagerName;

        var nopLatestVersion = await GetNopLatestVersionAsync();

        if (!string.IsNullOrEmpty(nopLatestVersion) && !nopLatestVersion.Equals(NopVersion.FULL_VERSION))
        {
            if (int.TryParse(nopLatestVersion.Replace(".", string.Empty),
                    out var latestReleaseVersion) && int.TryParse(NopVersion.FULL_VERSION.Replace(".", string.Empty),
                    out var currentVersion) && currentVersion < latestReleaseVersion)
            {
                model.NopLatestVersion =
                    string.Format(
                        await _localizationService.GetResourceAsync("Admin.System.SystemInfo.NopLatestVersion.Text"),
                        nopLatestVersion, NopLinksDefaults.OfficialSite.DownloadPage,
                        NopLinksDefaults.OfficialSite.ReleaseNotesPage);
            }
        }

        return model;
    }

    /// <summary>
    /// Prepare proxy connection warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareProxyConnectionWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //whether proxy is enabled
        if (!_proxySettings.Enabled)
            return;

        try
        {
            await _nopHttpClient.PingAsync();

            //connection is OK
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Pass,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.ProxyConnection.OK")
            });
        }
        catch
        {
            //connection failed
            models.Add(new SystemWarningModel
            {
                Level = SystemWarningLevel.Fail,
                Text = await _localizationService.GetResourceAsync("Admin.System.Warnings.ProxyConnection.Failed")
            });
        }
    }

    /// <summary>
    /// Prepare plugins warning model
    /// </summary>
    /// <param name="models">List of system warning models</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task PreparePluginsWarningModelAsync(IList<SystemWarningModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);

        //incompatible plugins
        await PrepareIncompatibleWarningModelAsync(models);

        //collision of loaded assembly
        await PreparePluginsCollisionsWarningModelAsync(models);

        //override the same interface
        await PreparePluginsOverrideSameInterfaceWarningModelAsync(models);

        //not active plugins
        await PreparePluginsEnabledWarningModelAsync(models);

        //not install plugins
        await PreparePluginsInstalledWarningModelAsync(models);
    }

    /// <summary>
    /// Prepare system warning models
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of system warning models
    /// </returns>
    public virtual async Task<IList<SystemWarningModel>> PrepareSystemWarningModelsAsync()
    {
        var models = new List<SystemWarningModel>();

        //store URL
        await PrepareStoreUrlWarningModelAsync(models);

        //recommendations
        await PrepareRecommendationsModelAsync(models);

        //primary exchange rate currency
        await PrepareExchangeRateCurrencyWarningModelAsync(models);

        //primary store currency
        await PreparePrimaryStoreCurrencyWarningModelAsync(models);

        //base measure weight
        await PrepareBaseWeightWarningModelAsync(models);

        //base dimension weight
        await PrepareBaseDimensionWarningModelAsync(models);

        //payment methods
        await PreparePaymentMethodsWarningModelAsync(models);

        //performance settings
        await PreparePerformanceSettingsWarningModelAsync(models);

        //validate write permissions (the same procedure like during installation)
        await PrepareFilePermissionsWarningModelAsync(models);

        //plugins
        await PreparePluginsWarningModelAsync(models);

        //proxy connection
        await PrepareProxyConnectionWarningModelAsync(models);

        //publish event and add another warnings (for example from plugins) 
        var warningEvent = new SystemWarningCreatedEvent();
        await _eventPublisher.PublishAsync(warningEvent);
        models.AddRange(warningEvent.SystemWarnings);

        return models;
    }

    /// <summary>
    /// Prepare maintenance model
    /// </summary>
    /// <param name="model">Maintenance model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the maintenance model
    /// </returns>
    public virtual async Task<MaintenanceModel> PrepareMaintenanceModelAsync(MaintenanceModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        model.DeleteGuests.EndDate = DateTime.UtcNow.AddDays(-7);
        model.DeleteGuests.OnlyWithoutShoppingCart = true;
        model.DeleteAbandonedCarts.OlderThan = DateTime.UtcNow.AddDays(-182);

        model.DeleteAlreadySentQueuedEmails.EndDate = DateTime.UtcNow.AddDays(-7);

        model.BackupSupported = _dataProvider.BackupSupported;

        try
        {
            model.DatabaseSize =
                string.Format(
                    await _localizationService.GetResourceAsync("Admin.System.Maintenance.ShrinkDatabase.DatabaseSize"),
                    Math.Round(await _dataProvider.GetDatabaseSizeAsync() / 1024.0M, 2));
        }
        catch (Exception e)
        {
            model.DatabaseSize = e.Message;
            await _logger.ErrorAsync(e.Message, e);
        }

        //prepare nested search model
        PrepareBackupFileSearchModel(model.BackupFileSearchModel);

        //prepare nested DeleteThumbsFiles model
        await PrepareDeleteThumbFilesModelAsync(model.DeleteThumbsFiles);

        return model;
    }

    /// <summary>
    /// Prepare paged backup file list model
    /// </summary>
    /// <param name="searchModel">Backup file search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the backup file list model
    /// </returns>
    public virtual Task<BackupFileListModel> PrepareBackupFileListModelAsync(BackupFileSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //get backup files
        var backupFiles = _maintenanceService.GetAllBackupFiles().ToPagedList(searchModel);

        //prepare list model
        var model = new BackupFileListModel().PrepareToGrid(searchModel, backupFiles, () =>
        {
            return backupFiles.Select(file => new BackupFileModel
            {
                Name = _fileProvider.GetFileName(file),

                //fill in additional values (not existing in the entity)
                Length = $"{_fileProvider.FileLength(file) / 1024f / 1024f:F2} Mb",

                Link = $"{_webHelper.GetStoreLocation()}db_backups/{_fileProvider.GetFileName(file)}"
            });
        });

        return Task.FromResult(model);
    }

    /// <summary>
    /// Prepare URL record search model
    /// </summary>
    /// <param name="searchModel">URL record search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the uRL record search model
    /// </returns>
    public virtual async Task<UrlRecordSearchModel> PrepareUrlRecordSearchModelAsync(UrlRecordSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //prepare available languages
        //we insert 0 as 'Standard' language.
        //let's insert -1 for 'All' language selection.
        await _baseAdminModelFactory.PrepareLanguagesAsync(searchModel.AvailableLanguages,
            defaultItemText: await _localizationService.GetResourceAsync("Admin.System.SeNames.List.Language.Standard"));
        searchModel.AvailableLanguages.Insert(0,
            new SelectListItem { Text = await _localizationService.GetResourceAsync("Admin.Common.All"), Value = "-1" });
        searchModel.LanguageId = -1;

        //prepare "is active" filter (0 - all; 1 - active only; 2 - inactive only)
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "0",
            Text = await _localizationService.GetResourceAsync("Admin.System.SeNames.List.IsActive.All")
        });
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "1",
            Text = await _localizationService.GetResourceAsync("Admin.System.SeNames.List.IsActive.ActiveOnly")
        });
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "2",
            Text = await _localizationService.GetResourceAsync("Admin.System.SeNames.List.IsActive.InactiveOnly")
        });

        //prepare page parameters
        searchModel.SetGridPageSize();

        return searchModel;
    }

    /// <summary>
    /// Prepare paged URL record list model
    /// </summary>
    /// <param name="searchModel">URL record search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the uRL record list model
    /// </returns>
    public virtual async Task<UrlRecordListModel> PrepareUrlRecordListModelAsync(UrlRecordSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        var isActive = searchModel.IsActiveId == 0 ? null : (bool?)(searchModel.IsActiveId == 1);
        var languageId = searchModel.LanguageId < 0 ? null : (int?)(searchModel.LanguageId);

        //get URL records
        var urlRecords = await _urlRecordService.GetAllUrlRecordsAsync(slug: searchModel.SeName,
            languageId: languageId, isActive: isActive,
            pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

        //prepare list model
        var model = await new UrlRecordListModel().PrepareToGridAsync(searchModel, urlRecords, () =>
        {
            return urlRecords.SelectAwait(async urlRecord =>
            {
                //fill in model values from the entity
                var urlRecordModel = urlRecord.ToModel<UrlRecordModel>();

                //fill in additional values (not existing in the entity)
                urlRecordModel.Name = urlRecord.Slug;
                urlRecordModel.Language = urlRecord.LanguageId == 0
                    ? await _localizationService.GetResourceAsync("Admin.System.SeNames.Language.Standard")
                    : (await _languageService.GetLanguageByIdAsync(urlRecord.LanguageId))?.Name ?? "Unknown";

                //details URL
                var detailsUrl = string.Empty;
                var entityName = urlRecord.EntityName?.ToLowerInvariant() ?? string.Empty;
                var httpContext = _httpContextAccessor.HttpContext;
                switch (entityName)
                {
                    case "blogpost":
                        detailsUrl = _linkGenerator.GetPathByAction(httpContext, "BlogPostEdit", "Blog", new { id = urlRecord.EntityId });
                        break;
                    case "category":
                        detailsUrl = _linkGenerator.GetPathByAction(httpContext, "Edit", "Category", new { id = urlRecord.EntityId });
                        break;
                    case "manufacturer":
                        detailsUrl = _linkGenerator.GetPathByAction(httpContext, "Edit", "Manufacturer", new { id = urlRecord.EntityId });
                        break;
                    case "product":
                        detailsUrl = _linkGenerator.GetPathByAction(httpContext, "Edit", "Product", new { id = urlRecord.EntityId });
                        break;
                    case "topic":
                        detailsUrl = _linkGenerator.GetPathByAction(httpContext, "Edit", "Topic", new { id = urlRecord.EntityId });
                        break;
                    case "vendor":
                        detailsUrl = _linkGenerator.GetPathByAction(httpContext, "Edit", "Vendor", new { id = urlRecord.EntityId });
                        break;
                }

                urlRecordModel.DetailsUrl = detailsUrl;

                return urlRecordModel;
            });
        });
        return model;
    }

    /// <summary>
    /// Prepare language selector model
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the language selector model
    /// </returns>
    public virtual async Task<LanguageSelectorModel> PrepareLanguageSelectorModelAsync()
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var model = new LanguageSelectorModel
        {
            CurrentLanguage = (await _workContext.GetWorkingLanguageAsync()).ToModel<LanguageModel>(),
            AvailableLanguages = (await _languageService
                    .GetAllLanguagesAsync(storeId: store.Id))
                .Select(language => language.ToModel<LanguageModel>()).ToList()
        };

        return model;
    }

    /// <summary>
    /// Prepare popular search term search model
    /// </summary>
    /// <param name="searchModel">Popular search term search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the popular search term search model
    /// </returns>
    public virtual Task<PopularSearchTermSearchModel> PreparePopularSearchTermSearchModelAsync(PopularSearchTermSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //prepare page parameters
        searchModel.SetGridPageSize(5);

        return Task.FromResult(searchModel);
    }

    /// <summary>
    /// Prepare paged popular search term list model
    /// </summary>
    /// <param name="searchModel">Popular search term search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the popular search term list model
    /// </returns>
    public virtual async Task<PopularSearchTermListModel> PreparePopularSearchTermListModelAsync(PopularSearchTermSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //get popular search terms
        var searchTermRecordLines = await _searchTermService.GetStatsAsync(pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

        //prepare list model
        var model = new PopularSearchTermListModel().PrepareToGrid(searchModel, searchTermRecordLines, () =>
        {
            return searchTermRecordLines.Select(searchTerm => new PopularSearchTermModel
            {
                Keyword = searchTerm.Keyword,
                Count = searchTerm.Count
            });
        });

        return model;
    }

    /// <summary>
    /// Prepare common statistics model
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the common statistics model
    /// </returns>
    public virtual async Task<CommonStatisticsModel> PrepareCommonStatisticsModelAsync()
    {
        var model = new CommonStatisticsModel
        {
            NumberOfOrders = (await _orderService.SearchOrdersAsync(pageIndex: 0, pageSize: 1, getOnlyTotalCount: true)).TotalCount
        };

        var customerRoleIds = new[] { (await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName)).Id };
        model.NumberOfCustomers = (await _customerService.GetAllCustomersAsync(customerRoleIds: customerRoleIds,
            pageIndex: 0, pageSize: 1, getOnlyTotalCount: true)).TotalCount;

        var returnRequestStatus = ReturnRequestStatus.Pending;
        model.NumberOfPendingReturnRequests = (await _returnRequestService.SearchReturnRequestsAsync(rs: returnRequestStatus,
            pageIndex: 0, pageSize: 1, getOnlyTotalCount: true)).TotalCount;

        model.NumberOfLowStockProducts =
            (await _productService.GetLowStockProductsAsync(getOnlyTotalCount: true)).TotalCount +
            (await _productService.GetLowStockProductCombinationsAsync(getOnlyTotalCount: true)).TotalCount;

        return model;
    }

    /// <summary>
    /// Prepare entity preview model
    /// </summary>
    /// <typeparam name="TModel">Model type</typeparam>
    /// <param name="model">Entity model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the entity preview model
    /// </returns>
    public virtual async Task<EntityPreviewModel> PrepareEntityPreviewModelAsync<TModel>(TModel model) where TModel : BaseNopEntityModel
    {
        var entityPreviewModel = new EntityPreviewModel { Id = model.Id, ModelType = model.GetType() };

        switch (model)
        {
            case BlogPostModel blogPostModel:
                var blogPost = await _blogService.GetBlogPostByIdAsync(blogPostModel.Id);
                entityPreviewModel.PreviewModels = await PrepareMultistorePreviewModelsAsync(blogPost);
                break;

            case CategoryModel categoryModel:
                var category = await _categoryService.GetCategoryByIdAsync(categoryModel.Id);
                entityPreviewModel.PreviewModels = await PrepareMultistorePreviewModelsAsync(category);
                break;

            case ManufacturerModel manufacturerModel:
                var manufacturerEntity = await _manufacturerService.GetManufacturerByIdAsync(manufacturerModel.Id);
                entityPreviewModel.PreviewModels = await PrepareMultistorePreviewModelsAsync(manufacturerEntity);
                break;

            case ProductModel productModel:
                var product = await _productService.GetProductByIdAsync(productModel.Id);
                entityPreviewModel.PreviewModels = await PrepareMultistorePreviewModelsAsync(product);
                break;

            case TopicModel topicModel:
                var topic = await _topicService.GetTopicByIdAsync(topicModel.Id);
                entityPreviewModel.PreviewModels = await PrepareMultistorePreviewModelsAsync(topic);
                break;
        }

        return entityPreviewModel;
    }

    /// <summary>
    /// Prepare multistore preview models for an entity
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    /// <param name="entity">Entity</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of multistore preview models for an entity
    /// </returns>
    public virtual async Task<IList<MultistorePreviewModel>> PrepareMultistorePreviewModelsAsync<TEntity>(TEntity entity)
        where TEntity : BaseEntity, ISlugSupported
    {
        var models = new List<MultistorePreviewModel>();
        var stores = await _storeService.GetAllStoresAsync();

        foreach (var store in stores)
        {
            if (!Uri.TryCreate(store.Url, UriKind.Absolute, out var url))
                continue;

            var targetUrl = await _nopUrlHelper
                .RouteGenericUrlAsync(entity, url.Scheme, url.IsDefaultPort ? url.Host : $"{url.Host}:{url.Port}", null,
                    null, false);

            if (entity is IPreviewSupported previewSupported && !string.IsNullOrEmpty(previewSupported.PreviewToken)) 
                targetUrl += $"?{NopSecurityDefaults.PreviewTokenQueryParamName}={previewSupported.PreviewToken}";

            models.Add(new()
            {
                StoreName = store.Name,
                Url = targetUrl
            });
        }

        return models;
    }

    #endregion
}