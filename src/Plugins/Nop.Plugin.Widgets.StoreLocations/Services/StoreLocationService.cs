using Nop.Core;
using Nop.Core.Caching;
using Nop.Data;
using Nop.Plugin.Widgets.StoreLocations.Domain;

namespace Nop.Plugin.Widgets.StoreLocations.Services;

/// <summary>
/// Store location service
/// </summary>
public class StoreLocationService : IStoreLocationService
{
    #region Constants

    /// <summary>
    /// Cache key for store locations
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : show hidden
    /// </remarks>
    protected readonly CacheKey _storeLocationAllKey = new("Nop.storelocation.all-{0}-{1}");
    protected const string STORE_LOCATION_PATTERN_KEY = "Nop.storelocation.";

    #endregion

    #region Fields

    protected readonly IRepository<StoreLocation> _storeLocationRepository;
    protected readonly IStaticCacheManager _staticCacheManager;

    #endregion

    #region Ctor

    public StoreLocationService(IRepository<StoreLocation> storeLocationRepository,
        IStaticCacheManager staticCacheManager)
    {
        _storeLocationRepository = storeLocationRepository;
        _staticCacheManager = staticCacheManager;
    }

    #endregion

    #region Methods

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
    public virtual async Task<IPagedList<StoreLocation>> GetAllStoreLocationsAsync(int storeId = 0, bool showHidden = false, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(_storeLocationAllKey, storeId, showHidden);
        var locations = await _staticCacheManager.GetAsync(cacheKey, async () => await _storeLocationRepository.GetAllAsync(query =>
        {
            if (storeId > 0)
                query = query.Where(location => location.StoreId == storeId || location.StoreId == 0);
            if (!showHidden)
                query = query.Where(location => location.Published);

            return query.OrderBy(location => location.DisplayOrder).ThenBy(location => location.Name);
        }));

        return new PagedList<StoreLocation>(locations, pageIndex, pageSize);
    }

    /// <summary>
    /// Gets a store location
    /// </summary>
    /// <param name="storeLocationId">Store location identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the store location
    /// </returns>
    public virtual async Task<StoreLocation> GetStoreLocationByIdAsync(int storeLocationId)
    {
        return await _storeLocationRepository.GetByIdAsync(storeLocationId);
    }

    /// <summary>
    /// Inserts a store location
    /// </summary>
    /// <param name="storeLocation">Store location</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertStoreLocationAsync(StoreLocation storeLocation)
    {
        await _storeLocationRepository.InsertAsync(storeLocation, false);
        await _staticCacheManager.RemoveByPrefixAsync(STORE_LOCATION_PATTERN_KEY);
    }

    /// <summary>
    /// Updates a store location
    /// </summary>
    /// <param name="storeLocation">Store location</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateStoreLocationAsync(StoreLocation storeLocation)
    {
        await _storeLocationRepository.UpdateAsync(storeLocation, false);
        await _staticCacheManager.RemoveByPrefixAsync(STORE_LOCATION_PATTERN_KEY);
    }

    /// <summary>
    /// Deletes a store location
    /// </summary>
    /// <param name="storeLocation">Store location</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteStoreLocationAsync(StoreLocation storeLocation)
    {
        await _storeLocationRepository.DeleteAsync(storeLocation, false);
        await _staticCacheManager.RemoveByPrefixAsync(STORE_LOCATION_PATTERN_KEY);
    }

    #endregion
}
