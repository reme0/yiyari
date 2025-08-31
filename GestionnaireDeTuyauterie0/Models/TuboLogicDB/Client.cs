using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    [Table("Clients", Schema = "dbo")]
    public partial class Client
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ClientID")]
        public int ClientId { get; set; }

        [Required]
        public string ClientName { get; set; }

        [Column("ville")]
        [Required]
        public string Ville { get; set; }

        public ICollection<ClientDatum> ClientData { get; set; }
    }
}