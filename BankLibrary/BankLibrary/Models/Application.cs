using BankLibrary.Data.DataForModels.Enum;
using BankLibrary.Models.BankApp.Models;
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

    public class Application : BasicModelWithModifications
    {
        private DateTime _lastModifiedDate;
        private ApplicationStatus _status;
        public uint Id { get; set; }
        public DateTime CreatedDate { get; set; }

        public DateTime LastModiffiedDate
        {
            get => _lastModifiedDate;
            set => SetField(ref _lastModifiedDate, value);
        }

        public ApplicationStatus Status
        {
            get => _status;
            set => SetField(ref _status, value);
        }

        public CreditType CreditType { get; set; }
        public decimal RequerstedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public uint TermMonts { get; set; }
        public decimal InterestRate { get; set; }
        public uint MothlyPayment { get; set; }
        public uint DownPayment { get; set; }
        public string Purpose { get; set; }
        public string ManagerComment { get; set; }
        public string RejectionReason { get; set; }
        public uint ClientId { get; set; }
        public Client Client { get; set; }
        public uint BrancId { get; set; }
        public Branch Branch { get; set; }
        public uint AdminId { get; set; }
        public Admin AssignedManager { get; set; }
        public List<Document> Documents { get; set; }
        public List<StatusHistory> StatusHistory { get; set; }

        public override string ToString()
        {
            return $"Заявка №{Id} | {Client?.LoginName} | {CreditType} | {Status}";

        }

    }
}
