using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Reflection.Emit;
using TP4.Models;

namespace TP4.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Movie>? Movies {  get; set; }
        public DbSet<Genre>? Genres { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<MembershipType> MembershipTypes { get; set; }
        public DbSet<AuditLog>? AuditLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder builder) { base.OnModelCreating(builder);
            builder.Entity<Customer>()
                   .HasOne(c => c.MembershipType)
                   .WithMany(m => m.Customers)
                   .HasForeignKey(c => c.MembershipTypeId);
  
        }


    }
}
