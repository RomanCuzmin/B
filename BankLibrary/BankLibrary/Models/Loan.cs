using BankLibrary.Data.DataForModels.Enum;
using BankLibrary.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankLibrary.Models
{
    using System;
    using System.Collections.Generic;

    namespace BankApp.Models
    {

        public class Loan
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            [Column("Id")]
            public int Id { get; set; }
            [Column("ApplicationId")]        
            public int ApplicationId { get; set; }
            [NotMapped]
            public Application OriginalApplication { get; set; }
            [Column("ClientId")]
            public uint ClientId { get; set; }
            [NotMapped]
            public Client Client { get; set; }
            [Column("BranchId")]
            public int BranchId { get; set; }
            [NotMapped]
            public Branch Branch { get; set; }
            [Column("OriginalAmount")]
            public decimal OriginalAmount { get; set; }
            [Column("RemainingBalance")]
            public decimal RemainingBalance { get; set; }
            [Column("InterestRate")]
            public decimal InterestRate { get; set; }
            [Column("TotalTermMonths")]
            public int TotalTermMonths { get; set; }
            [Column("PaidMonths")]
            public int PaidMonths { get; set; }
            [Column("MonthlyPayment")]
            public decimal MonthlyPayment { get; set; }
            [Column("StartDate")]
            public DateTime StartDate { get; set; }
            [Column("NextPaymentDate")]
            public DateTime NextPaymentDate { get; set; }
            [Column("NextPaymentAmount")]
            public decimal NextPaymentAmount { get; set; }
            [Column("IsDelinquent")]
            public bool IsDelinquent { get; set; }
            [Column("DelinqentDays")]
            public int? DelinquentDays { get; set; }
            [Column("Status")]
            public StatusCredit Status {  get; set; }
            [NotMapped]
            public List<LoanPayment> Payments { get; set; } = new();
        }
    }
}
