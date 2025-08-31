using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    [Table("Totals", Schema = "dbo")]
    public partial class Total
    {
        [Key]
        [Column("ClientID")]
        [Required]
        public int ClientId { get; set; }

        public Client Client { get; set; }

        [Required]
        public decimal TotalQuantité { get; set; }

        [Required]
        public decimal TotalValeur { get; set; }
    }
}