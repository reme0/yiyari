using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    [Table("PVC_Types", Schema = "dbo")]
    public partial class PvcType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PVCTypeID")]
        public int PvctypeId { get; set; }

        [Required]
        public string Designation { get; set; }

        [Required]
        public decimal PrixUnitaire { get; set; }

        public ICollection<ClientDatum> ClientData { get; set; }
    }
}