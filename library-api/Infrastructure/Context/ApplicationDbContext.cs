using library_api.Domain.Entities;
using library_api.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace library_api.Infrastructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<BookEntity> Books { get; set; }
        public DbSet<LoanEntity> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new BookConfiguration());
            modelBuilder.ApplyConfiguration(new LoanConfiguration());
        }
    }
}
