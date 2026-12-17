using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Adds the LinkedIn locale resources to every language. <see cref="LinkedInLinkMigration"/> used
/// AddOrUpdateLocaleResource, which only writes the default (English) language, so stores running
/// in other languages showed the raw resource keys (Antares customization)
/// </summary>
[NopMigration("2026-12-04 00:00:01", "Antares. Add LinkedIn locale resources to all languages", MigrationProcessType.Update)]
public class LinkedInLocalesMigration : MigrationBase
{
    private static readonly Dictionary<string, string> _english = new()
    {
        ["footer.followus.linkedin"] = "LinkedIn",
        ["admin.configuration.settings.generalcommon.linkedinlink"] = "LinkedIn URL",
        ["admin.configuration.settings.generalcommon.linkedinlink.hint"] = "Specify your LinkedIn page URL. Leave empty if you have no such page.",
    };

    private static readonly Dictionary<string, string> _spanish = new()
    {
        ["footer.followus.linkedin"] = "LinkedIn",
        ["admin.configuration.settings.generalcommon.linkedinlink"] = "URL de LinkedIn",
        ["admin.configuration.settings.generalcommon.linkedinlink.hint"] = "Especifique la URL de su página de LinkedIn. Déjelo vacío si no tiene una.",
    };

    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var syncCodeHelper = EngineContext.Current.Resolve<ISyncCodeHelper>();

        var names = _english.Keys.ToArray();
        var existing = syncCodeHelper
            .GetAllEntities<LocaleStringResource>(query => query.Where(resource => names.Contains(resource.ResourceName.ToLower())))
            .Select(resource => (resource.LanguageId, Name: resource.ResourceName.ToLowerInvariant()))
            .ToHashSet();

        var resourcesToInsert = syncCodeHelper.GetAllLanguages(true)
            .SelectMany(language =>
            {
                var values = string.Equals(language.UniqueSeoCode, "es", StringComparison.InvariantCultureIgnoreCase) ? _spanish : _english;

                return values
                    .Where(value => !existing.Contains((language.Id, value.Key)))
                    .Select(value => new LocaleStringResource { LanguageId = language.Id, ResourceName = value.Key, ResourceValue = value.Value });
            })
            .ToList();

        if (!resourcesToInsert.Any())
            return;

        syncCodeHelper.InsertEntities(resourcesToInsert);

        EngineContext.Current.Resolve<IStaticCacheManager>()
            .RemoveByPrefixAsync(NopEntityCacheDefaults<LocaleStringResource>.Prefix).Wait();
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary
    }
}
