using Microsoft.EntityFrameworkCore;
using RepositoryPatternSherKhan.Models;

namespace RepositoryPatternSherKhan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Income> Tbl_Income { get; set; }
        public DbSet<Expense> Tbl_Expenses { get; set; }
        public DbSet<Category> Tbl_Categories { get; set; }
        public DbSet<Bank> Tbl_Banks { get; set; }
    }
}
