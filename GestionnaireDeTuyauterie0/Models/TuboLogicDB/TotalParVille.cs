using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    [Table("TotalParVille", Schema = "dbo")]
    public partial class TotalParVille
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("VilleID")]
        public int VilleId { get; set; }

        [Required]
        public string Ville { get; set; }

        [Required]
        public decimal TotalValeurVille { get; set; }

        [Required]
        public decimal TotalQuantiteVille { get; set; }

        [Required]
        public int NombreClients { get; set; }

        public DateTime? DateCalcul { get; set; }
    }
}