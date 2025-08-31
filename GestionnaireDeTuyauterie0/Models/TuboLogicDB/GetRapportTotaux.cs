using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    public partial class GetRapportTotaux
    {
        public string Type { get; set; }

        public decimal Valeur { get; set; }

        public decimal Quantité { get; set; }

        public string Ville { get; set; }

        public DateTime? DateCalcul { get; set; }
    }
}