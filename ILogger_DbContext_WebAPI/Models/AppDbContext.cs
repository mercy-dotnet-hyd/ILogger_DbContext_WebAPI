using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ILogger_DbContext_WebAPI.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
