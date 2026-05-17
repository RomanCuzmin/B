using BankLibrary.Data.DataForModels.Enum;
using BankLibrary.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text;

namespace BankLibrary.Models
{
    public class Transaction : BasicModelWithModifications
    {
        private string _description;
        private StatusTransaction _statusTransaction;
   
        [Key]
        [Column("ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public uint Id { get; set; }
        [Column("AcountId")]
        public uint AccountId { get; set; }
        [NotMapped]
        public BankAccount Account { get; set; }
        [Column("Description")]
        public string Description
        {
            get => _description;
            set => SetField(ref _description, value);
        }

        [Column("Amount")]
        public decimal Amount {  get; set; }
        [Column("Date")]
        public DateTime Date {  get; set; }
        [Column("Type")]
        public TransactionType Type {  get; set; }

        [Column("Status")]
        public StatusTransaction Status
        {
            get => _statusTransaction;
            set => SetField(ref _statusTransaction, value);
        }

        [Column("CategoryIcon")]
        public string CategoryIcon {  get; set; }
        [Column("CategoryColor")]
        public string CategoryColor {  get; set; }
    }
}
