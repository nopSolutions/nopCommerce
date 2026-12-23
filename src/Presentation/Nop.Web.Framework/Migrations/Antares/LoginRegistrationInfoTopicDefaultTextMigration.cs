using FluentMigrator;
using Nop.Core.Caching;
using Nop.Core.Domain.Topics;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Helpers;

namespace Nop.Web.Framework.Migrations.Antares;

/// <summary>
/// Replaces the stock English placeholder of the "LoginRegistrationInfo" topic with the Spanish text (Antares customization).
/// With only one published language nopCommerce ignores the localized values and shows the topic's own title and body,
/// so the Spanish values added by <see cref="LoginRegistrationInfoTopicMigration"/> aren't used
/// </summary>
[NopMigration("2026-12-23 00:00:02", "Antares. Spanish default text for the login / registration topic", MigrationProcessType.Update)]
public class LoginRegistrationInfoTopicDefaultTextMigration : MigrationBase
{
    private const string TOPIC_SYSTEM_NAME = "LoginRegistrationInfo";
    private const string STOCK_TITLE = "About login / registration";
    private const string STOCK_BODY_TEXT = "Put your login / registration information here";

    private const string TITLE = "Inicio de sesión y registro";
    private const string BODY = "<p>Inicia sesión con tu cuenta para consultar el estado de tus pedidos, guardar tus direcciones y comprar más rápido.</p>" +
        "<p>Si aún no tienes una cuenta, regístrate en pocos segundos. Ante cualquier duda, comunícate con nosotros y te ayudaremos.</p>";

    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var syncCodeHelper = EngineContext.Current.Resolve<ISyncCodeHelper>();

        var topics = syncCodeHelper.GetAllEntities<Topic>(query => query.Where(topic => topic.SystemName == TOPIC_SYSTEM_NAME));

        //change only what is still the stock placeholder, keeping any text entered in the admin site
        var topicsToUpdate = new List<Topic>();
        foreach (var topic in topics)
        {
            var updated = false;

            if (string.Equals(topic.Title?.Trim(), STOCK_TITLE, StringComparison.InvariantCultureIgnoreCase))
            {
                topic.Title = TITLE;
                updated = true;
            }

            if (topic.Body?.Contains(STOCK_BODY_TEXT, StringComparison.InvariantCultureIgnoreCase) == true)
            {
                topic.Body = BODY;
                updated = true;
            }

            if (updated)
                topicsToUpdate.Add(topic);
        }

        if (!topicsToUpdate.Any())
            return;

        syncCodeHelper.UpdateEntities(topicsToUpdate);

        EngineContext.Current.Resolve<IStaticCacheManager>().RemoveByPrefixAsync(NopEntityCacheDefaults<Topic>.Prefix).Wait();
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary
    }
}
