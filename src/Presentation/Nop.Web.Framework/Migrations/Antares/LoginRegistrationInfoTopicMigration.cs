using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Topics;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Adds the Spanish title and body of the "LoginRegistrationInfo" topic shown on the login page,
/// which otherwise displays the stock English placeholder (Antares customization)
/// </summary>
[NopMigration("2026-12-23 00:00:00", "Antares. Spanish text for the login / registration topic", MigrationProcessType.Update)]
public class LoginRegistrationInfoTopicMigration : MigrationBase
{
    private const string TOPIC_SYSTEM_NAME = "LoginRegistrationInfo";

    private static readonly Dictionary<string, string> _spanish = new()
    {
        [nameof(Topic.Title)] = "Inicio de sesión y registro",
        [nameof(Topic.Body)] = "<p>Inicia sesión con tu cuenta para consultar el estado de tus pedidos, guardar tus direcciones y comprar más rápido.</p>" +
            "<p>Si aún no tienes una cuenta, regístrate en pocos segundos. Ante cualquier duda, comunícate con nosotros y te ayudaremos.</p>",
    };

    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var syncCodeHelper = EngineContext.Current.Resolve<ISyncCodeHelper>();

        var topicIds = syncCodeHelper
            .GetAllEntities<Topic>(query => query.Where(topic => topic.SystemName == TOPIC_SYSTEM_NAME))
            .Select(topic => topic.Id)
            .ToList();

        var spanishIds = syncCodeHelper.GetAllLanguages(true)
            .Where(language => string.Equals(language.UniqueSeoCode, "es", StringComparison.InvariantCultureIgnoreCase))
            .Select(language => language.Id)
            .ToList();

        if (!topicIds.Any() || !spanishIds.Any())
            return;

        //keep any value already entered in the admin site
        var existing = syncCodeHelper
            .GetAllEntities<LocalizedProperty>(query => query.Where(property =>
                property.LocaleKeyGroup == nameof(Topic) && topicIds.Contains(property.EntityId) && spanishIds.Contains(property.LanguageId)))
            .Where(property => !string.IsNullOrWhiteSpace(property.LocaleValue))
            .Select(property => (property.EntityId, property.LanguageId, property.LocaleKey))
            .ToHashSet();

        var propertiesToInsert = (
            from topicId in topicIds
            from languageId in spanishIds
            from value in _spanish
            where !existing.Contains((topicId, languageId, value.Key))
            select new LocalizedProperty
            {
                EntityId = topicId,
                LanguageId = languageId,
                LocaleKeyGroup = nameof(Topic),
                LocaleKey = value.Key,
                LocaleValue = value.Value
            }).ToList();

        if (!propertiesToInsert.Any())
            return;

        syncCodeHelper.InsertEntities(propertiesToInsert);

        var cacheManager = EngineContext.Current.Resolve<IStaticCacheManager>();
        cacheManager.RemoveByPrefixAsync(NopEntityCacheDefaults<LocalizedProperty>.Prefix).Wait();
        cacheManager.RemoveByPrefixAsync("Nop.localizedproperty.").Wait();
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary
    }
}
