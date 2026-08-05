using DataAccess.Concrete;
using Microsoft.EntityFrameworkCore;

public class EfStockTrackingDal : IStockTrackingDal
{
    private readonly LibraryDbContext _context;

    public EfStockTrackingDal(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<StockChangeDto>> GetStockChangesAsync(long lastLsn)
    {
        // CDC tablosundan değişen kitap ID'lerini yakalayıp güncel stoğu Books tablosundan çekiyoruz
        var sql = @"
        SELECT DISTINCT
            t.[__$operation] AS Operation,
            b.[Id] AS BookId,
            b.[Title],
            b.[Stock]
        FROM [cdc].[dbo_Books_CT] t
        INNER JOIN [Books] b ON t.[Id] = b.[Id]
        WHERE t.[__$operation] = 4"; // Sadece Güncelleme (Update) işlemlerini alıyoruz

        var changes = await _context.Database
            .SqlQueryRaw<StockChangeDto>(sql)
            .ToListAsync();

        return changes;
    }
}