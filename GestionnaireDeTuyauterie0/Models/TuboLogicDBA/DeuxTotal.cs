using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    [Table("DeuxTotals", Schema = "dbo")]
    public partial class DeuxTotal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int Id { get; set; }

        [Required]
        public string TypeTotal { get; set; }

        [Required]
        public decimal ValeurTotal { get; set; }

        public DateTime? DateCalcul { get; set; }
    }
}