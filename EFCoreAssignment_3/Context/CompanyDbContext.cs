using EFCoreAssignment_3.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAssignment_3.Context
{
    internal class CompanyDbContext : DbContext
    {
        //public DbSet<Employees> Employees { get; set; } 
        public DbSet<FulltimeEmployee> FulltimeEmployees { get; set; } 
        public DbSet<ParttimeEmployee> ParttimeEmployees { get; set; } 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=CompanyDbase;Trusted_Connection =true;trustServerCertificate = true;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region TPH
            //modelBuilder.Entity<FulltimeEmployee>()
            //    .HasBaseType<Employees>()
            //    .HasDiscriminator<string>("EmpType")
            //    .HasValue<FulltimeEmployee>("FTE");
            //modelBuilder.Entity<ParttimeEmployee>()
            //    .HasBaseType<Employees>()
            //    .HasDiscriminator<string>("EmpType")
            //    .HasValue<ParttimeEmployee>("PTE");
            #endregion
        }

    }
}
