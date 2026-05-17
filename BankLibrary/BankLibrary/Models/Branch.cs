using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankLibrary.Models
{
    namespace BankApp.Models
    {
        public class Branch
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            [Column("Id")]
            public int Id { get; set; }
            [Column("Name")]
            public string Name { get; set; }
            [Column("Addres")]
            public string Address { get; set; }
            [Column("Phone")]
            public string Phone { get; set; }
            [Column("WorkingHouse")]
            public string WorkingHours { get; set; }
            [Column("IsActive")]
            public bool IsActive { get; set; } = true;
            public uint ApplicationId { get; set; }
            public Application Application { get; set; }
        }
    }
}
