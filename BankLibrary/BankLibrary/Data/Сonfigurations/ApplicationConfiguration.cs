using BankLibrary.Models;
using BankLibrary.Models.BankApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankLibrary.Data.Сonfigurations
{
    public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
    {
        public void Configure(EntityTypeBuilder<Application> builder)
        {
            #region Настройка таблицы 
            builder.ToTable("Aplications");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(a => a.CreatedDate)
                   .HasColumnName("CreatedDate")
                   .IsRequired();
            builder.Property(a => a.LastModiffiedDate)
                   .HasColumnName("LastModiffiedDate")
                   .IsRequired();
            builder.Property(a => a.Status)
                   .HasColumnName("ApplicationStatus")
                   .IsRequired();
            builder.Property(a => a.CreditType)
                   .HasColumnName("CreditType")
                   .IsRequired();
            builder.Property(a => a.RequerstedAmount)
                   .HasColumnName("RequestedAmount")
                   .IsRequired();
            builder.Property(a => a.ApprovedAmount)
                   .HasColumnName("ApprivedAmount")
                   .IsRequired();
            builder.Property(a => a.TermMonts)
                   .HasColumnName("TermMonts")
                   .IsRequired();
            builder.Property(a => a.InterestRate)
                   .HasColumnName("InterestRate")
                   .IsRequired();
            builder.Property(a => a.MothlyPayment)
                   .HasColumnName("MonthlyPayment")
                   .IsRequired();
            builder.Property(a => a.DownPayment)
                   .HasColumnName("DownPayment")
                   .IsRequired();
            builder.Property(a => a.Purpose)
                   .HasColumnName("Purpose")
                   .IsRequired();
            builder.Property(a => a.ManagerComment)
                   .HasColumnName("ManagerComment")
                   .IsRequired(false);
            builder.Property(a => a.RejectionReason)
                   .HasColumnName("RejectionReason")
                   .IsRequired(false);
            #endregion

            #region Настройка связи
            builder.HasOne(application => application.Client)
                   .WithMany(client => client.Applications)
                   .HasForeignKey(application => application.ClientId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(application => application.AssignedManager)
                   .WithMany(admin => admin.Applications)
                   .HasForeignKey(application => application.AdminId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(application => application.Branch)
                   .WithOne(branch => branch.Application)
                   .HasForeignKey<Application>(application => application.BrancId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(application => application.Documents)
                   .WithOne(document => document.Application)
                   .HasForeignKey(document => document.ApplicationId);
            #endregion
        }
    }
}
