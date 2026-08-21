using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application.Trips.Command
{
    public class UpdateTripCommand: IRequest<bool>
    {
        public Guid Id { get; set; }  
        public Guid AccountId { get; set; }
        public required string Title { get; set; }
        public string? Category { get; set; }
        public string? Currency { get; set; }
        public decimal? PlannedBudget { get; set; }
        public string? Status { get; set; }
        public bool IsPublic { get; set; } = false;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
    public class UpdateTripCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateTripCommand, bool>
    {
        public async Task<bool> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<Trip>();
            await unitOfWork.Trips.UpdateTripAsync(item);

            return true;
        }
       
    }

}
