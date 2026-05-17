using System;
using System.Collections.Generic;
using System.Text;

namespace BankLibrary.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace BankApp.Models
    {
        public class LoanPayment
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            [Column("Id")]
            public int Id { get; set; }
            [Column("LoanId")]
            public int LoanId { get; set; }
            [NotMapped]
            public Loan Loan { get; set; }
            [Column("PaymentDate")]
            public DateTime PaymentDate { get; set; }
            [Column("Amount")]
            public decimal Amount { get; set; }
            [Column("PrincipalAmount")]
            public decimal PrincipalAmount { get; set; }
            [Column("InterestAmount")]
            public decimal InterestAmount { get; set; }
            [Column("IsOneTimes")]
            public bool IsOnTime { get; set; }
        }
    }
}
