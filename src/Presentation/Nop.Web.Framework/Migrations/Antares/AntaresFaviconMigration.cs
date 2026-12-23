using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Configuration;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;
using Nop.Web.Framework.Extensions;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Points the favicon and app icons to the Antares logo shipped in wwwroot/icons/antares (Antares customization).
/// The icons uploaded from the admin site go to wwwroot/icons/icons_{storeId}, which isn't kept between deployments
/// </summary>
[NopMigration("2026-12-23 00:00:01", "Antares. Favicon and app icons with the Antares logo", MigrationProcessType.Update)]
public class AntaresFaviconMigration : MigrationBase
{
    private const string HEAD_CODE =
        "<link rel=\"icon\" type=\"image/svg+xml\" href=\"/icons/antares/favicon.svg?v=1\">" +
        "<link rel=\"icon\" type=\"image/png\" sizes=\"32x32\" href=\"/icons/antares/favicon-32x32.png?v=1\">" +
        "<link rel=\"icon\" type=\"image/png\" sizes=\"16x16\" href=\"/icons/antares/favicon-16x16.png?v=1\">" +
        "<link rel=\"shortcut icon\" href=\"/icons/antares/favicon.ico?v=1\">" +
        "<link rel=\"apple-touch-icon\" sizes=\"180x180\" href=\"/icons/antares/apple-touch-icon.png?v=1\">" +
        "<link rel=\"manifest\" href=\"/icons/antares/site.webmanifest?v=1\">" +
        "<meta name=\"theme-color\" content=\"#7bd51d\">";

    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        this.SetSetting<CommonSettings, string>(settings => settings.FaviconAndAppIconsHeadCode, settings => settings.FaviconAndAppIconsHeadCode = HEAD_CODE);

        //values overridden per store (e.g. an icon uploaded from the admin site with a store scope)
        var syncCodeHelper = EngineContext.Current.Resolve<ISyncCodeHelper>();
        var name = $"{nameof(CommonSettings)}.{nameof(CommonSettings.FaviconAndAppIconsHeadCode)}".ToLowerInvariant();
        var storeSettings = syncCodeHelper
            .GetAllEntities<Setting>(query => query.Where(setting => setting.Name == name && setting.StoreId != 0))
            .Where(setting => setting.Value != HEAD_CODE)
            .ToList();

        foreach (var setting in storeSettings)
            setting.Value = HEAD_CODE;

        if (storeSettings.Any())
            syncCodeHelper.UpdateEntities(storeSettings);

        //the settings are already cached when the update migrations run, so the new value wouldn't be used until a restart
        EngineContext.Current.Resolve<IStaticCacheManager>().RemoveByPrefixAsync(NopEntityCacheDefaults<Setting>.Prefix).Wait();
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary
    }
}
