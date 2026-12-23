using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Adds the "Order completed" message shown while the store doesn't ship nor take payments,
/// so the customer knows that Antares will get in touch (Antares customization)
/// </summary>
[NopMigration("2026-12-17 00:00:01", "Antares. Add order completed message for orders without payment and shipping", MigrationProcessType.Update)]
public class CheckoutCompletedLocalesMigration : MigrationBase
{
    private static readonly Dictionary<string, string> _english = new()
    {
        ["checkout.completed.storewillcontactyou"] = "Thank you for your order! Antares will contact you soon to arrange payment and delivery.",
    };

    private static readonly Dictionary<string, string> _spanish = new()
    {
        ["checkout.completed.storewillcontactyou"] = "¡Gracias por tu compra! Muy pronto Antares se comunicará contigo para coordinar el pago y la entrega.",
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
