using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class Activity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        //owendtype
        public TimeSlot2 TimeSlot { get; set; }
        
        //Forgien Key
        public int TripPackageId { get; set; }

        //Navigation
        public TripPackage TripPackages { get; set; }


    }

    [Owned]
    public class TimeSlot2
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public override string ToString()
        {
            return $"{StartTime.ToString("hh\\:mm")} - {EndTime.ToString("hh\\:mm")}";
        }
    }

}
