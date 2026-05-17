using BankLibrary.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text;

namespace BankLibrary.Models
{
    public class PersonalData : BasicModelWithModifications
    {
        private string _surName;
        private string _name;
        private string _patronymic;
        private string _phoneNumber;
        private string _email;
        [Column("Id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public uint Id { get; set; }
        [Column("UserId")]
        public uint UserId { get; set; }
        [NotMapped]
        public Client? Client { get; set; }
        [NotMapped]
        public Admin? Admin { get; set; }
        [Column("SurName")]
        public string SurName
        {
            get => _surName;
            set => SetField(ref _surName, value);
        }

        [Column("Name")]
        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        [Column("Patronymic")]
        public string Patronymic
        {
            get => _patronymic;
            set => SetField(ref _patronymic, value);
        }

        [Column("PhoneNumber")]
        public string PhoneNumber
        {
            get => _phoneNumber;
            set => SetField(ref _phoneNumber, value);
        }

        [Column("Email")]
        public string Email
        {
            get => _email;
            set => SetField(ref _email, value);
        }

        [Column("DateOfBirth")]
        public DateTime DateOfBirth { get; set; }
    }
}
