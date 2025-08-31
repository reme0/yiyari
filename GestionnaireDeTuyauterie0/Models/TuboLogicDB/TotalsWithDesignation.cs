using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    [Table("TotalsWithDesignation", Schema = "dbo")]
    public partial class TotalsWithDesignation
    {
        [Column("ClientID")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string ClientName { get; set; }

        [Required]
        public string Designation { get; set; }

        [Required]
        public decimal TotalQuantité { get; set; }

        [Required]
        public decimal TotalValeur { get; set; }
    }
}