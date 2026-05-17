using BankLibrary.Data.DataForModels.Enum;
using BankLibrary.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace BankLibrary.Models
{
    public class Deposit : BasicModelWithModifications
    {
        private uint _theAmount;
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public uint Id { get; set; }
        [Column("ClientId")]
        public uint ClientId { get; set; }
        [NotMapped]
        public Client Client { get; set; }
        [Column("TheAmount")]
        public uint TheAmount
        {
            get => _theAmount;
            set => SetField(ref _theAmount, value);
        }

        [Column("TheInterestRate")]
        public uint TheInterestRate { get; set; }
        [Column("MethoodOfInterestAccrual")]
        public TheMethodOfInterestAccrual MethodOfInterestAccrual { get; set; }
        [Column("Type")]
        public TypeOfDeposit Type { get; set; }
        [Column("MinimumBalance")]
        public uint MinimumBalance { get; set; }
    }
}
