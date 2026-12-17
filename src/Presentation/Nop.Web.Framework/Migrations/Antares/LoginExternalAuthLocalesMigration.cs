using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Adds the "Or continue with your email" separator shown on the login page between the external
/// methods (Google) and the classic login/register forms, to every language (Antares customization)
/// </summary>
[NopMigration("2026-12-14 00:00:01", "Antares. Add login page external authentication separator locale resource", MigrationProcessType.Update)]
public class LoginExternalAuthLocalesMigration : MigrationBase
{
    private static readonly Dictionary<string, string> _english = new()
    {
        ["account.login.externalauth.orcontinuewithemail"] = "Or continue with your email",
    };

    private static readonly Dictionary<string, string> _spanish = new()
    {
        ["account.login.externalauth.orcontinuewithemail"] = "O continúa con tu correo electrónico",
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
