using BankLibrary.Data.DataForModels.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankLibrary.Models
{
    public class Document
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public uint Id { get; set; }
        [Column("DocumentName")]
        public string DocumentName { get; set; }
        [Column("DocumentType")]
        public DocumentType Type { get; set; }
        [Column("FilePath")]
        public string FilePath { get; set; }
        [Column("UploadDate")]
        public DateTime? UploadDate { get; set; }
        [Column("IsVerified")]
        public bool IsVerified { get; set; }
        [Column("VerifiedBy")]
        public string? VerifiedBy { get; set; }
        [Column("VerificationDate")]
        public DateTime? VerificationDate { get; set; }
        public uint ApplicationId {  get; set; }
        public Application Application { get; set; }
    }
}
