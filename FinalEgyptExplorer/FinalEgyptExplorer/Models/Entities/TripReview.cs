using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class TripReview
    {
        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment   { get; set; }

        public int UserId { get; set; }
        public int TripPackageId { get; set; }

        // Navigation
        public User User { get; set; }
        public TripPackage TripPackage { get; set; }


    }
}
