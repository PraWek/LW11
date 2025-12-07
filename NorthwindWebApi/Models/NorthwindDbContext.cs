using Microsoft.EntityFrameworkCore;
using NorthwindWebApi.Models;
using System.Collections.Generic;

namespace NorthwindWebApi.Data
{
    /// <summary>
    /// контекст базы данных Northwind
    /// </summary>
    public class NorthwindDbContext : DbContext
    {
        /// <summary>
        /// создаёт экземпляр контекста
        /// </summary>
        /// <param name="options">параметры конфигурации</param>
        public NorthwindDbContext(DbContextOptions<NorthwindDbContext> options)
            : base(options) { }

        /// <summary>набор товаров</summary>
        public DbSet<Product> Products { get; set; } = null!;
    }
}
