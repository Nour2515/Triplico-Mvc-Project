using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class LandMark
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Entry_Fee { get; set; }

        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        //Forgien Key
        public int DestinationId { get; set; }
 
        //navigation
        public Destination Destination { get; set; }
    }
    
}
