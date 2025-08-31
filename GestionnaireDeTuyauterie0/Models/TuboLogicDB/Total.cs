using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    [Table("Totals", Schema = "dbo")]
    public partial class Total
    {
        [Key]
        [Column("ClientID")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public decimal TotalQuantité { get; set; }

        [Required]
        public decimal TotalValeur { get; set; }
    }
}