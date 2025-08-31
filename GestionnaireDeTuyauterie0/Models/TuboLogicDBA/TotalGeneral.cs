using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    [Table("TotalGeneral", Schema = "dbo")]
    public partial class TotalGeneral
    {
        [Required]
        public decimal TotalValeurGenerale { get; set; }
    }
}