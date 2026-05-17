using BankLibrary.Data.DataForModels.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BankLibrary.Models
{
    public class ProductOffer
    {
        [Column("Id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Column("Name")]
        public string Name { get; set; }
        [Column("Description")]
        public string Description { get; set; }
        [Column("Icon")]
        public string Icon { get; set; }
        [Column("TypeOffer")]
        public TypeProductOffer TypeOffer { get; set; }
        [Column("InterestRate")]
        public decimal? InterestRate { get; set; }
        [Column("CreditLimit")]
        public decimal? CreditLimit { get; set; }
        [Column("IsPopular")]
        public bool IsPopular { get; set; }
        [Column("BacrgroundColor")]
        public string BackgroundCollor { get; set; }
    }
}
