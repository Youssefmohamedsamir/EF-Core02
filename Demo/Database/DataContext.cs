using Demo.Configration;
using Demo.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Database
{
    internal class DataContext : DbContext
    {

        public DataContext() : base()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=DemoDB;User Id=sa;Password=Your_password123;TrustServerCertificate = true");
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Employee>().ToTable("EmployeeTable");
            //modelBuilder.Entity<Employee>().HasKey(E => E.Emp_Id);
            //modelBuilder.Entity<Employee>().Property(E => E.Emp_Id).UseIdentityColumn(10,10);
            //modelBuilder.Entity<Employee>().Property(E => E.Name)
            //    .HasColumnName("Emp_Name")
            //    .HasMaxLength(100)
            //    .HasColumnType("varchar(20)");

            //modelBuilder.Entity<Employee>().Property(E => E.Salary)
            //    .HasPrecision(10, 2)
            //    .HasMaxLength(100);
            ////.HasColumnType("decimal(10,2)");

            //modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("Check_Constrain_Age", "[Age] Between 22 And 40"));
            ////modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("Check_Constrain_Age_Allowed", "[Age] IN (22 , 33 , 24)"));
            ////modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("Check_Constrain_Age_Denied", "[Age] Not IN (22 , 33 , 24)"));

            //modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("Check_Constrain_Email", "[Email] Like '%@%.%'"));
            //modelBuilder.Entity<Employee>().Property(E => E.Email).IsRequired();

            //modelBuilder.Entity<Employee>().Property(E => E.UserName);

            //modelBuilder.Entity<Employee>().Property(E => E.Time)
            //    .HasDefaultValueSql("Getdate()");
            //   // .HasDefaultValue(DateTime.Now);
            //    //.HasComputedColumnSql("Getdate()");//Every time you fetch the data it will get the current date time

            modelBuilder.ApplyConfiguration<Employee>(new DataConfigering() );
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

        internal object Entry<T>()
        {
            throw new NotImplementedException();
        }

        public DbSet<Employee> Employees { get; set; }


    }
}
