using Microsoft.EntityFrameworkCore;
using System;

namespace backend.Models
{
    public class Stock
    {
        public int StockId { get; set; }
        public decimal StockPrice { get; set; }
        public string StockName { get; set; } = string.Empty;
        public DateTime StockIssueDate { get; set; }
        public string StockCode { get; set; } = string.Empty;
    }

    public class StockDbContext : DbContext
    {
        public StockDbContext(DbContextOptions<StockDbContext> options) : base(options) { }
        public DbSet<Stock> Stocks { get; set; }
    }
}
