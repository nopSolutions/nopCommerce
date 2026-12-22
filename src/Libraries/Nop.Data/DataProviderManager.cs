using Nop.Core;
using Nop.Data.DataProviders;

namespace Nop.Data;

/// <summary>
/// Represents the data provider manager
/// </summary>
public static class DataProviderManager
{
    #region Methods

    /// <summary>
    /// Gets data provider by specific type
    /// </summary>
    /// <param name="dataProviderType">Data provider type</param>
    /// <returns></returns>
    public static INopDataProvider GetDataProvider(DataProviderType dataProviderType)
    {
        return dataProviderType switch
        {
            DataProviderType.SqlServer => new MsSqlNopDataProvider(),
            DataProviderType.MySql => new MySqlNopDataProvider(),
            DataProviderType.PostgreSQL => new PostgreSqlDataProvider(),
            _ => throw new NopException($"Not supported data provider name: '{dataProviderType}'"),
        };
    }

    #endregion
}