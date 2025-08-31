using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    [Table("TotalVille", Schema = "dbo")]
    public partial class TotalVille
    {
        [Required]
        public string Ville { get; set; }

        [Required]
        public decimal TotalValeurVille { get; set; }
    }
}