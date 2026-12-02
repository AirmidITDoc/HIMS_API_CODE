namespace HIMS.API.Models.Common
{
    public class RequestContext
    {
        public int StoreId { get; set; }
        public int UnitId { get; set; }
        public IReadOnlySet<int> AssignedStoreIds { get; set; } = new HashSet<int>();

        public bool CanAccessStore(long storeId) =>
            storeId > 0 && storeId <= int.MaxValue &&
            (storeId == StoreId || AssignedStoreIds.Contains((int)storeId));
    }

}
