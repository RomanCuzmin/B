using BankLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankLibrary.Data.Сonfigurations
{
    public class BankCardConfiguration : IEntityTypeConfiguration<BankCard>
    {
        
        public void Configure(EntityTypeBuilder<BankCard> builder)
        {
            #region Настройка таблицы
            builder.ToTable("BankCards");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id)
                   .HasColumnName("ID")               
                   .UseIdentityColumn();
            builder.Property(c => c.PaymentSystem)
                   .HasColumnName("TypeOfPaymentSystem")
                   .IsRequired();
            builder.Property(c => c.IssuingBank)
                   .HasColumnName("IssuingBank")
                   .HasMaxLength(5)
                   .IsRequired();
            builder.Property(c => c.InternalAccountNumber)
                   .HasColumnName("InternalAccountNumber")
                   .HasMaxLength(6)
                   .IsRequired();
            builder.Property(c => c.TheCheckDigit)
                   .HasColumnName("CheckDigit")
                   .HasMaxLength(1)
                   .IsRequired();
            builder.Property(c => c.CVICode)
                   .HasColumnName("CVICode")
                   .HasMaxLength(4)
                   .IsRequired();
            builder.Property(c => c.PinCode)
                   .HasColumnName("PinCode")
                   .HasMaxLength(4)
                   .IsRequired(false);
            builder.Property(c => c.ValidUntil)
                   .HasColumnName("ValidUntil")
                   .IsRequired();
            builder.Property(c => c.FailedPinAttempts)
                   .HasColumnName("FailedPinAttempts")
                   .IsRequired(false);
            builder.Property(c => c.LockedUntil)
                   .HasColumnName("LockedUntil")
                   .IsRequired(false);
            builder.Property(c => c.LastPinChange)
                   .HasColumnName("LastPinChange")
                   .IsRequired(false);
            builder.Property(c => c.RequiresPinChange)
                   .HasColumnName("RequiresPinChange")
                   .IsRequired();
            #endregion

            #region Настройка игнора
            builder.Ignore(c => c.FullNumber);
            builder.Ignore(c => c.DisplayValidUntil);
            builder.Ignore(c => c.IsActive); 
            builder.Ignore(c => c.IsLocked);
            #endregion

            #region Настройка связи 
            builder.HasOne(card => card.BankAccount)
                   .WithMany(account => account.BankCards)
                   .HasForeignKey(card => card.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
