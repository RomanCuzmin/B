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
    public class Client : BasicModelWithModifications
    {
        private string _loginName;
        private string _password;
        private PassportData _passport;
        private PersonalData _personal;
        private Address _address;
        private NotificationType _notificationType;
        private bool _isVerification;

        [Key]
        [Column("ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("LoginName")]
        public string LoginName
        {
            get => _loginName;
            set => SetField(ref _loginName, value);
        }

        [Column("Password")]
        public string Password
        {
            get => _password;
            set => SetField(ref _password, value);
        }

        [NotMapped]
        public PassportData Passport
        {
            get => _passport;
            set => SetField(ref _passport, value);
        }

        [NotMapped]
        public PersonalData Personal
        {
            get => _personal;
            set => SetField(ref _personal, value);
        }

        [NotMapped]
        public Address Addres
        {
            get => _address;
            set => SetField(ref _address, value);
        }

        [Column("Notification")]
        public NotificationType Notification
        {
            get => _notificationType;
            set => SetField(ref _notificationType, value);
        }
        [Column("IsVerification")]
        public bool IsVerification
        {
            get => _isVerification;
            set => SetField(ref _isVerification, value);
        }
        
        public List<Application> Applications { get; set; }
    }
}
