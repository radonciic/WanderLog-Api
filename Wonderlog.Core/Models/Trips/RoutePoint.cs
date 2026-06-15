using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wonderlog.Core.Models.Trips
{
    public class RoutePoint
    {
        public Guid Id { get; set; }
        public Guid DestinationId { get; set; }  
        public string Note { get; set; }
    }
}
