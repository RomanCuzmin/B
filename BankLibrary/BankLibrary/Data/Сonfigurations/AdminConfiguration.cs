using BankLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankLibrary.Data.Сonfigurations
{
    public class AdminConfiguration : IEntityTypeConfiguration<Admin>
    {
        public void Configure(EntityTypeBuilder<Admin> builder)
        {
            #region Настройка таблицы
            builder.ToTable("Admins");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(a => a.ServiceNumber)
                   .HasColumnName("ServiceNumber")
                   .IsRequired();
            #endregion
            #region Настройка связи
            builder.HasOne(admin => admin.PassportData)
                   .WithOne(passportData => passportData.Admin)
                   .HasForeignKey<Admin>(admin => admin.PassportDataId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(admin => admin.PersonalData)
                   .WithOne(personalData => personalData.Admin)
                   .HasForeignKey<Admin>(admin => admin.PersonalDataId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(admin => admin.Addres)
                   .WithOne(address => address.Admin)
                   .HasForeignKey<Admin>(admin => admin.AddresId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(admin => admin.Applications)
                   .WithOne(application => application.AssignedManager)
                   .HasForeignKey(application => application.AdminId)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion

        }
    }
}
