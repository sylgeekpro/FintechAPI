using FINTECH.Model;
using Microsoft.EntityFrameworkCore;

namespace FINTECH.Data
{
    public class FintechDbContext : DbContext
    {

        public FintechDbContext(DbContextOptions<FintechDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        
    }

    
}
