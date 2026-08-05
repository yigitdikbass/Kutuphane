public interface IStockTrackingDal
{
    Task<List<StockChangeDto>> GetStockChangesAsync(long lastLsn);
}