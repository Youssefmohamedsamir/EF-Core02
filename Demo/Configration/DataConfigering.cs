using Demo.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Configration
{
    internal class DataConfigering : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            #region Employee Table
            builder.ToTable("EmployeeTable");
            builder.HasKey(E => E.Emp_Id);
            builder.Property(E => E.Emp_Id).UseIdentityColumn(10, 10);
            builder.Property(E => E.Name)
                .HasColumnName("Emp_Name")
                .HasMaxLength(100)
                .HasColumnType("varchar(20)");

            builder.Property(E => E.Salary)
                .HasPrecision(10, 2)
                .HasMaxLength(100);
            //.HasColumnType("decimal(10,2)");

            builder.ToTable(E => E.HasCheckConstraint("Check_Constrain_Age", "[Age] Between 22 And 40"));
            //modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("Check_Constrain_Age_Allowed", "[Age] IN (22 , 33 , 24)"));
            //modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("Check_Constrain_Age_Denied", "[Age] Not IN (22 , 33 , 24)"));

            builder.ToTable(E => E.HasCheckConstraint("Check_Constrain_Email", "[Email] Like '%@%.%'"));
            builder.Property(E => E.Email).IsRequired();

            builder.Property(E => E.UserName);

            builder.Property(E => E.Time)
                .HasDefaultValueSql("Getdate()");
            // .HasDefaultValue(DateTime.Now);
            //.HasComputedColumnSql("Getdate()");//Every time you fetch the data it will get the current date time

            #endregion
        }
    }
}
