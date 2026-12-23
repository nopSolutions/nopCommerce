using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Configuration;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Orders;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;
using Nop.Web.Framework.Extensions;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Simplifies the checkout to "confirm the order": the billing address, shipping and payment steps are skipped
/// while the store doesn't ship nor take payments yet; each step can be enabled again in the order settings (Antares customization)
/// </summary>
[NopMigration("2026-12-17 00:00:00", "Antares. Skip billing address, shipping and payment checkout steps", MigrationProcessType.Update)]
public class SimplifiedCheckoutMigration : MigrationBase
{
    private static readonly Dictionary<string, string> _english = new()
    {
        ["admin.configuration.settings.order.disableshippingcheckoutsteps"] = "Disable shipping steps",
        ["admin.configuration.settings.order.disableshippingcheckoutsteps.hint"] = "Check to place orders without shipping: the \"Shipping address\" and \"Shipping method\" steps are skipped during checkout.",
        ["admin.configuration.settings.order.disablepaymentcheckoutsteps"] = "Disable payment steps",
        ["admin.configuration.settings.order.disablepaymentcheckoutsteps.hint"] = "Check to place orders without taking a payment: the \"Payment method\" and \"Payment information\" steps are skipped during checkout and the order payment stays pending until it's marked as paid.",
    };

    private static readonly Dictionary<string, string> _spanish = new()
    {
        ["admin.configuration.settings.order.disableshippingcheckoutsteps"] = "Desactivar los pasos de envío",
        ["admin.configuration.settings.order.disableshippingcheckoutsteps.hint"] = "Marque para que los pedidos no requieran envío: se omiten los pasos \"Dirección de envío\" y \"Método de envío\" al finalizar el pedido.",
        ["admin.configuration.settings.order.disablepaymentcheckoutsteps"] = "Desactivar los pasos de pago",
        ["admin.configuration.settings.order.disablepaymentcheckoutsteps.hint"] = "Marque para registrar los pedidos sin cobrar: se omiten los pasos \"Método de pago\" e \"Información de pago\" al finalizar el pedido y el pago queda pendiente hasta marcarlo como pagado.",
    };

    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        this.SetSetting<OrderSettings, bool>(settings => settings.DisableBillingAddressCheckoutStep, settings => settings.DisableBillingAddressCheckoutStep = true);
        this.SetSetting<OrderSettings, bool>(settings => settings.DisableShippingCheckoutSteps, settings => settings.DisableShippingCheckoutSteps = true);
        this.SetSetting<OrderSettings, bool>(settings => settings.DisablePaymentCheckoutSteps, settings => settings.DisablePaymentCheckoutSteps = true);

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

        if (resourcesToInsert.Any())
            syncCodeHelper.InsertEntities(resourcesToInsert);

        //the settings are already cached when the update migrations run, so the new values wouldn't be used until a restart
        var staticCacheManager = EngineContext.Current.Resolve<IStaticCacheManager>();
        staticCacheManager.RemoveByPrefixAsync(NopEntityCacheDefaults<Setting>.Prefix).Wait();
        staticCacheManager.RemoveByPrefixAsync(NopEntityCacheDefaults<LocaleStringResource>.Prefix).Wait();
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary
    }
}
