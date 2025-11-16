using Billset.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Billset.Db
{
    public class BillsetDbContext : DbContext
    {
        public BillsetDbContext(DbContextOptions<BillsetDbContext> opt) : base(opt)
        {
            
        }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
