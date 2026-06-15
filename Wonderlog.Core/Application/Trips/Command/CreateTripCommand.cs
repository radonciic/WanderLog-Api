using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wonderlog.Core.Application.Trips.Command
{
    public class CreateTripCommand:IRequest<bool>
    {
        public required string Title { get; set; }
    }
}
