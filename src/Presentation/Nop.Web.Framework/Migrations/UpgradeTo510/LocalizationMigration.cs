using FluentMigrator;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Web.Framework.Extensions;

namespace Nop.Web.Framework.Migrations.UpgradeTo510;

[NopUpdateMigration("2026-10-28 00:00:00", "5.10", UpdateMigrationType.Localization)]
public class LocalizationMigration : MigrationBase
{
    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        #region Delete locales

        this.DeleteLocaleResources(new List<string>
        {
            
        });

        #endregion

        #region Rename locales

        this.RenameLocales(new Dictionary<string, string>
        {
            
        });

        #endregion

        #region Add or update locales

        this.AddOrUpdateLocaleResource(new Dictionary<string, string>
        {
            //#7741
            ["Admin.IPreviewSupportedModel.Fields.PreviewToken"] = "Preview token",
            ["Admin.IPreviewSupportedModel.Fields.PreviewToken.Hint"] = "The token to grant permission for eny customer to preview this item. Leave empty to switch off preview permission.",
            ["Admin.IPreviewSupportedModel.Fields.PreviewToken.Generate"] = "Generate new",
            ["Admin.IPreviewSupportedModel.Fields.PreviewToken.SaveBeforeUse"] = "The changes will take effect only after saving",
        });

        #endregion
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}