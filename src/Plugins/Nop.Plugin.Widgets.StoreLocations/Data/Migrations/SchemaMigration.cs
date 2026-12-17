using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Widgets.StoreLocations.Domain;

namespace Nop.Plugin.Widgets.StoreLocations.Data.Migrations;

[NopMigration("2026-12-14 12:00:00", "Widgets.StoreLocations base schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {
        this.CreateTableIfNotExists<StoreLocation>();
    }

    /// <summary>
    /// Collects the DOWN migration expressions
    /// </summary>
    public override void Down()
    {
        this.DeleteTableIfExists<StoreLocation>();
    }
}
