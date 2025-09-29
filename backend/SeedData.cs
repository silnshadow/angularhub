using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new StockDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<StockDbContext>>());
        if (context.Stocks.Any()) return;
        context.Stocks.AddRange(
            new backend.Models.Stock { StockId = 1, StockPrice = 100, StockName = "Stock 1", StockIssueDate = DateTime.Now.AddDays(-1), StockCode = "STK0001" },
            new backend.Models.Stock { StockId = 2, StockPrice = 200, StockName = "Stock 2", StockIssueDate = DateTime.Now.AddDays(-2), StockCode = "STK0002" },
            new backend.Models.Stock { StockId = 3, StockPrice = 300, StockName = "Stock 3", StockIssueDate = DateTime.Now.AddDays(-3), StockCode = "STK0003" }
        );
        context.SaveChanges();
    }
}
