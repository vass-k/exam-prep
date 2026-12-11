using exam_prep.Entities;
using Microsoft.EntityFrameworkCore;

namespace exam_prep.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Loan>()
                .HasOne(loan => loan.Client)
                .WithMany(client => client.Loans)
                .HasForeignKey(loan => loan.ClientId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}