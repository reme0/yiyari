using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    [Table("Client_Summary", Schema = "dbo")]
    public partial class ClientSummary
    {
        [Required]
        public string ClientName { get; set; }

        [Required]
        public string Designation { get; set; }

        [Required]
        public int QteCalcule { get; set; }

        [Required]
        public int QteDevis { get; set; }

        public int? Diffirence { get; set; }

        public decimal? Percentage { get; set; }
    }
}