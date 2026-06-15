using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wonderlog.Core.Models.Trips
{
    public class Destination
    {
        public Guid Id { get; set; } 
        public string Name { get; set; }
        public string Country { get; set; } 
        public string City { get; set; }   
        public string Description { get; set; } 

        //za povezivanje sa drugim klasama 
        public Guid TripId { get; set; } 

    }
}
