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
    public class BankAccount : BasicModelWithModifications
    {
        private string _accountName;
        private decimal? _balance;
        public uint Id { get; set; }
        public uint UserId { get; set; }
        public Client Client { get; set; }
        public BalanceAccountNumberType TypeAmount { get; set; }
        public CurrencyCode Currency { get; set; }
        public string TheCheckDigit { get; set; }
        public CodeOfTheBankDivision CodeOfTheDivision { get; set; }
        public string InternalAccountNumber { get; set; }

        public decimal? Balance
        {
            get => _balance;
            set => SetField(ref _balance, value);
        }

        public string AccountName
        {
            get => _accountName;
            set => SetField(ref _accountName, value);
        }

        public ICollection<BankCard> BankCards { get; set; } = new List<BankCard>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public string FullNumber => TypeAmount.ToString() + Currency.ToString() + TheCheckDigit + CodeOfTheDivision.ToString() + InternalAccountNumber;
    }
}
