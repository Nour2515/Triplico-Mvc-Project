using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class Hotel
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int rating   { get; set; }
        //Forgin Key
        public int DestinationId { get; set; }

        //navigation
        public Destination Destination { get; set; }
        public ICollection<Room> Rooms { get; set; } = new List<Room>();

    }
}
