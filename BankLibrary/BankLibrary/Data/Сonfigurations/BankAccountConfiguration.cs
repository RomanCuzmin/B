using BankLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankLibrary.Data.Сonfigurations
{
    public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.ToTable("BankAccounts");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(a => a.TypeAmount)
                   .HasColumnName("BalanceAccountNumberType")
                   .IsRequired();
            builder.Property(a => a.Currency)
                   .HasColumnName("CurrencyCode")
                   .IsRequired();
            builder.Property(a => a.TheCheckDigit)
                   .HasColumnName("TheCheckDigit")
                   .IsRequired();
            builder.Property(a => a.CodeOfTheDivision)
                   .HasColumnName("CodeOfTheDivision")
                   .IsRequired();
            builder.Property(a => a.InternalAccountNumber)
                   .HasColumnName("InternalAccountNumber")
                   .IsRequired();
        }
    }

}
