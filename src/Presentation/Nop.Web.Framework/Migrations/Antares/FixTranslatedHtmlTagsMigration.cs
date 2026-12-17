using System.Text.RegularExpressions;
using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Repairs HTML tags broken by machine-translated language packs, e.g. the Spanish
/// "El producto se ha añadido a su < a href = "{0}" > carrito de la compra < /a>",
/// which the browser shows as plain text instead of a link (Antares customization)
/// </summary>
[NopMigration("2026-12-04 00:00:00", "Antares. Fix broken HTML tags in translated locale resources", MigrationProcessType.Update)]
public class FixTranslatedHtmlTagsMigration : MigrationBase
{
    //a tag with whitespace right after "<" or around "/" (e.g. "< a href = ...>", "< /a>", "</ a>")
    private static readonly Regex _brokenTag = new(@"<(?:\s+(/?)\s*|(/)\s+)([a-zA-Z][a-zA-Z0-9]*)\b([^<>]*)>", RegexOptions.Compiled);
    private static readonly Regex _attributeSpacing = new(@"\s*=\s*", RegexOptions.Compiled);

    /// <summary>
    /// Repair broken HTML tags in the passed text
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>Text with the tags repaired</returns>
    public static string FixHtmlTags(string value)
    {
        return _brokenTag.Replace(value, match =>
        {
            var slash = match.Groups[1].Value + match.Groups[2].Value;
            var attributes = _attributeSpacing.Replace(match.Groups[4].Value, "=").TrimEnd();

            return $"<{slash}{match.Groups[3].Value.ToLowerInvariant()}{attributes}>";
        });
    }

    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var syncCodeHelper = EngineContext.Current.Resolve<ISyncCodeHelper>();

        var resources = syncCodeHelper.GetAllEntities<LocaleStringResource>(query => query.Where(resource => resource.ResourceValue.Contains("<")));

        var resourcesToUpdate = new List<LocaleStringResource>();
        foreach (var resource in resources)
        {
            var value = FixHtmlTags(resource.ResourceValue);
            if (value == resource.ResourceValue)
                continue;

            resource.ResourceValue = value;
            resourcesToUpdate.Add(resource);
        }

        if (!resourcesToUpdate.Any())
            return;

        syncCodeHelper.UpdateEntities(resourcesToUpdate);

        EngineContext.Current.Resolve<IStaticCacheManager>()
            .RemoveByPrefixAsync(NopEntityCacheDefaults<LocaleStringResource>.Prefix).Wait();
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary
    }
}
