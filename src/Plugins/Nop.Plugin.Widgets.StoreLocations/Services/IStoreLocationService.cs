using Nop.Core;
using Nop.Plugin.Widgets.StoreLocations.Domain;

namespace Nop.Plugin.Widgets.StoreLocations.Services;

/// <summary>
/// Store location service
/// </summary>
public interface IStoreLocationService
{
    /// <summary>
    /// Gets all store locations
    /// </summary>
    /// <param name="storeId">The store identifier; pass 0 to load all records</param>
    /// <param name="showHidden">A value indicating whether to load unpublished locations</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the store locations
    /// </returns>
    Task<IPagedList<StoreLocation>> GetAllStoreLocationsAsync(int storeId = 0, bool showHidden = false, int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets a store location
    /// </summary>
    /// <param name="storeLocationId">Store location identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the store location
    /// </returns>
    Task<StoreLocation> GetStoreLocationByIdAsync(int storeLocationId);

    /// <summary>
    /// Inserts a store location
    /// </summary>
    /// <param name="storeLocation">Store location</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertStoreLocationAsync(StoreLocation storeLocation);

    /// <summary>
    /// Updates a store location
    /// </summary>
    /// <param name="storeLocation">Store location</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateStoreLocationAsync(StoreLocation storeLocation);

    /// <summary>
    /// Deletes a store location
    /// </summary>
    /// <param name="storeLocation">Store location</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteStoreLocationAsync(StoreLocation storeLocation);
}
