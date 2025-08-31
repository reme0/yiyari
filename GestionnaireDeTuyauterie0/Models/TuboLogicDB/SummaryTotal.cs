using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    [Table("SummaryTotals", Schema = "dbo")]
    public partial class SummaryTotal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SummaryID")]
        public int SummaryId { get; set; }

        [Required]
        public string Type { get; set; }

        public string Ville { get; set; }

        [Required]
        public decimal TotalValeur { get; set; }

        [Required]
        public decimal TotalQuantite { get; set; }

        public int? NombreClients { get; set; }

        public decimal? PourcentageValeur { get; set; }

        public decimal? PourcentageQuantite { get; set; }

        public DateTime? DateCalcul { get; set; }
    }
}