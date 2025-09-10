using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoMVC.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DemoMVC.DataAccess.Data.Configuritions
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Depeartment>
    {
        public void Configure(EntityTypeBuilder<Depeartment> builder)
        {
            builder.Property(D => D.Id)
                .UseIdentityColumn(10,10);
            builder.Property(D => D.Name)
                .HasColumnType("varchar(20)");
             builder.Property(D => D.Code)
                .HasColumnType("varchar(20)");
            builder.Property(D => D.CreatedOn)
                .HasDefaultValueSql("GetDate()");
            builder.Property(D => D.LastModifiedOn)
                .HasComputedColumnSql("GetDate()");
        }
    }
}
