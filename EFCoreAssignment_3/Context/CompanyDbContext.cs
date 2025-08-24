using EFCoreAssignment_3.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAssignment_3.Context
{
    internal class CompanyDbContext : DbContext
    {
        #region Mapping Inhertance
        //public DbSet<Employees> Employees { get; set; } 
        //public DbSet<FulltimeEmployee> FulltimeEmployees { get; set; } 
        //public DbSet<ParttimeEmployee> ParttimeEmployees { get; set; } 
        #endregion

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

            modelBuilder.Entity<Employees>(b =>
            {
                b.ToTable("Employee")
                 .HasKey(id => id.Id);
                b.Property(p => p.Name)
                .HasMaxLength(20)
                .IsRequired()
                .HasColumnType("VarChar");
                b.Property(p => p.phone)
                .HasMaxLength(11)
                .IsRequired()
                .HasColumnType("VarChar");
                b.HasOne(x => x.departments)
                 .WithMany(x => x.employees)
                 .HasForeignKey(x => x.DeptId);
            });
        }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<Departments> Departments { get; set; }

    }
}
