using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankLibrary.Models
{
    public class Admin
    {
        public uint Id { get; set; }
        public string ServiceNumber { get; set; }
        public uint PassportDataId { get; set; }
        public PassportData PassportData { get; set; }
        public uint PersonalDataId {  get; set; }
        public PersonalData PersonalData { get; set; }
        public uint AddresId { get; set; }
        public Address Addres { get; set; }
        public ICollection<Application> Applications = new List<Application>();
    }
}
