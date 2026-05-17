using BankLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankLibrary.Data.Сonfigurations
{
    public class AddresConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            #region Настройка таблицы
            builder.ToTable("Addres");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(a => a.RegistrationDate)
                   .HasColumnName("RegistrationDate")
                   .IsRequired();
            builder.Property(a => a.Area)
                   .HasColumnName("Area")
                   .HasMaxLength(30)
                   .IsRequired();
            builder.Property(a => a.City)
                   .HasColumnName("City")
                   .HasMaxLength(30)
                   .IsRequired();
            builder.Property(a => a.Street)
                   .HasColumnName("Street")
                   .HasMaxLength(30)
                   .IsRequired();
            builder.Property(a => a.Building)
                   .HasColumnName("Building")
                   .HasMaxLength(30)
                   .IsRequired();
            builder.Property(a => a.Apartment)
                   .HasColumnName("Apartament")
                   .HasMaxLength(30)
                   .IsRequired();
            builder.Property(a => a.Code)
                   .HasColumnName("Code")
                   .HasMaxLength(30)
                   .IsRequired();
            #endregion

            #region Настройка Связи
            builder.HasOne(Address => Address.Admin)               
                   .WithOne(Addmin => Addmin.Addres)           
                   .HasForeignKey<Address>(Addres => Addres.UserId)   
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(Address => Address.Client)
                   .WithOne(Client => Client.Addres)
                   .HasForeignKey<Address>(Addres => Addres.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
