using BankLibrary.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;

namespace BankLibrary.Models
{
    public class Address : BasicModelWithModifications
    {
        private DateTime _registrationDate;
        private string _area;
        private string _city;
        private string _street;
        private string _building;
        private string _apartment;
        private string _code;

        [Column("Id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public uint Id { get; set; }
        [Column("UserId")]
        public uint UserId { get; set; }
        [Column("RegistrationDate")]
        public DateTime RegistrationDate
        {
            get => _registrationDate;
            set => SetField(ref _registrationDate, value);
        }

        [Column("Area")]
        public string Area
        {
            get => _area;
            set => SetField(ref _area, value);
        }

        [Column("City")]
        public string City
        {
            get => _city;
            set => SetField(ref field, value);
        }

        [Column("Street")]
        public string Street
        {
            get => _street;
            set => SetField(ref _street, value);
        }

        [Column("Building")]
        public string Building
        {
            get => _building;
            set => SetField(ref _building, value);
        }

        [Column("Apartament")]
        public string Apartment
        {
            get => _apartment;
            set => SetField(ref _apartment, value);
        }

        [Column("Code")]
        public string Code
        {
            get => _code;
            set => SetField(ref _code, value);
        }

        [NotMapped]
        public Admin Admin { get; set; }
        [NotMapped]
        public Client Client { get; set; }
    }
}
