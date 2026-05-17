using BankLibrary.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text;

namespace BankLibrary.Models
{
    public class PassportData : BasicModelWithModifications
    {
        private string _passportIssued;
        private string _unitCode;
        private DateTime _dateOfIssue;
        private string _series;
        private string _number;

        [Column("Id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public uint Id { get; set; }
        [Column("UserId")]
        public uint UserId { get; set; }
        [NotMapped]
        public Client? Client { get; set; }
        [NotMapped]
        public Admin? Admin { get; set; }

        [Column("PassportIssued")]
        public string PassportIssued
        {
            get => _passportIssued;
            set => SetField(ref _passportIssued, value);
        }

        [Column("UnitCode")]
        public string UnitCode
        {
            get => _unitCode;
            set => SetField(ref _unitCode, value);
        }

        [Column("DateOfIssue")]
        public DateTime DateOfIssue
        {
            get => _dateOfIssue;
            set => SetField(ref _dateOfIssue, value);
        }

        [Column("Series")]
        public string Series
        {
            get => _series;
            set => SetField(ref _series, value);
        }

        [Column("Number")]
        public string Number
        {
            get => _number;
            set => SetField(ref _number, value);
        }

        public string SeriesNumber => $"{Series} {Number}".Trim();

        public string MaskedNumber => !string.IsNullOrEmpty(Series) && !string.IsNullOrEmpty(Number)
            ? $"{Series} {Number.Substring(0, 2)}** ***"
            : string.Empty;

        public override string ToString() => $"Паспорт: {MaskedNumber}, выдан: {DateOfIssue:dd.MM.yyyy}";
    }
}
