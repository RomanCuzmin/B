using BankLibrary.Data.DataForModels.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankLibrary.Models
{
    public class StatusHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public uint Id { get; set; }
        [Column("ApplicationId")]
        public uint ApplicationId;
        [NotMapped]
        public Application Application { get; set; }
        [Column("Date")]
        public DateTime Date { get; set; }
        [Column("Status")]
        public ApplicationStatus Status { get; set; }
        [Column("Coment")]
        public string Comment { get; set; }
        [Column("ChangedBy")]
        public string ChangegBy { get; set; }
    }
}
