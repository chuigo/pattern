using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class DBContext : DbContext
    {
        public DbSet<EmployeeDTO> Employees => Set<EmployeeDTO>();
        public DbSet<IntermidiateEnglishCertificateDTO> Certificates => Set<IntermidiateEnglishCertificateDTO>();
        public DbSet<AcademicDegreeDTO> Degrees => Set<AcademicDegreeDTO>();
        public DBContext(string connectionstring) : base(new DbContextOptionsBuilder<DBContext>()
            .UseSqlServer(connectionstring).Options)
        { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeDTO>().ToTable("Employees");
            modelBuilder.Entity<IntermidiateEnglishCertificateDTO>().ToTable("Certificates");
            modelBuilder.Entity<AcademicDegreeDTO>().ToTable("Degrees");

            modelBuilder.Entity<AcademicDegreeDTO>()
                .HasOne<EmployeeDTO>()
                .WithMany()
                .HasForeignKey(d => d.EmployeeID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<IntermidiateEnglishCertificateDTO>()
                .HasOne<EmployeeDTO>()
                .WithMany()
                .HasForeignKey(d => d.EmployeeID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
