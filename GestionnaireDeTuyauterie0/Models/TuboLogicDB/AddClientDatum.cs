using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDB
{
    public partial class AddClientDatum
    {
        public int QteCalcule { get; set; }

        public int QteDevis { get; set; }

        public int? Différence { get; set; }

        public decimal? Percentage { get; set; }
    }
}