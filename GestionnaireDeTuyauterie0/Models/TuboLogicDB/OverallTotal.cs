using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    [Table("OverallTotal", Schema = "dbo")]
    public partial class OverallTotal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("TotalID")]
        public int TotalId { get; set; }

        [Required]
        public decimal TotalValeurGenerale { get; set; }

        [Required]
        public decimal TotalQuantiteGenerale { get; set; }

        public DateTime? DateCalcul { get; set; }
    }
}