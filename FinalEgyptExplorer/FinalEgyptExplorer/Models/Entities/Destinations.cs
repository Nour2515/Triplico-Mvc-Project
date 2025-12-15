using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class Destination { 

      public int Id { get; set; }
        public string Name { get; set; }    

        public string Description { get; set; }

        public string? Image { get; set; }
        public ICollection<LandMark> LandMarks { get; set; }
        public ICollection<Hotel> Hotels { get; set; }
        public ICollection<TripPackage> TripPackages { get; set; }


    }
}
