using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Widgets.StoreLocations.Domain;

namespace Nop.Plugin.Widgets.StoreLocations.Data.Mapping;

/// <summary>
/// Represents a store location entity builder
/// </summary>
public class StoreLocationBuilder : NopEntityBuilder<StoreLocation>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(StoreLocation.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(StoreLocation.Address)).AsString(1000).Nullable()
            .WithColumn(nameof(StoreLocation.Phone)).AsString(100).Nullable()
            .WithColumn(nameof(StoreLocation.Email)).AsString(200).Nullable()
            .WithColumn(nameof(StoreLocation.OpeningHours)).AsString(400).Nullable()
            .WithColumn(nameof(StoreLocation.Latitude)).AsDecimal(18, 8)
            .WithColumn(nameof(StoreLocation.Longitude)).AsDecimal(18, 8);
    }

    #endregion
}
