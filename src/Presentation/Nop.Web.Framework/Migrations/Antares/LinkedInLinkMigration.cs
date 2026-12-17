using FluentMigrator;
using Nop.Core.Domain;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Web.Framework.Extensions;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Adds the LinkedIn link to the store social media settings (Antares customization)
/// </summary>
[NopMigration("2026-12-03 00:00:00", "Antares. Add LinkedIn link to social media settings", MigrationProcessType.Update)]
public class LinkedInLinkMigration : MigrationBase
{
    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        this.SetSettingIfNotExists<StoreInformationSettings, string>(settings => settings.LinkedInLink, "https://ar.linkedin.com/company/antares-technologies-srl");

        this.AddOrUpdateLocaleResource(new Dictionary<string, string>
        {
            ["Footer.FollowUs.LinkedIn"] = "LinkedIn",
            ["Admin.Configuration.Settings.GeneralCommon.LinkedInLink"] = "LinkedIn URL",
            ["Admin.Configuration.Settings.GeneralCommon.LinkedInLink.Hint"] = "Specify your LinkedIn page URL. Leave empty if you have no such page.",
        });
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary
    }
}
