using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    [Table("Client_Data", Schema = "dbo")]
    public partial class ClientDatum
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DataID")]
        public int DataId { get; set; }

        [Column("ClientID")]
        public int? ClientId { get; set; }

        public Client Client { get; set; }

        [Column("PVCTypeID")]
        public int? PvctypeId { get; set; }

        public PvcType PvcType { get; set; }

        [Required]
        public int QteCalcule { get; set; }

        [Required]
        public int QteDevis { get; set; }

        public int? Diffirence { get; set; }

        public decimal? Percentage { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string CalculatedPercentage { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string DisplayPercentage { get; set; }
    }
}