using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionnaireDeTuyauterie.Models.TuboLogicDBA
{
    public partial class AddClientDatum
    {
        public int QteCalcule { get; set; }

        public int QteDevis { get; set; }

        public int? Diffirence { get; set; }

        public decimal? Percentage { get; set; }
    }
}