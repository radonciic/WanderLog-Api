using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mapster;
using MediatR;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class UpdateItineraryItemsCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public Guid? DestinationId { get; set; }
        public string? Type { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? DurationTime { get; set; }
        public decimal? EstimatedCost { get; set; }
        public string? Location { get; set; }
        public string? Notes { get; set; }
        public string? Url { get; set; }
        public string? ReservationNum { get; set; }
    }

    public class UpdateItineraryItemsCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateItineraryItemsCommand, bool>
    {
        public async Task<bool> Handle(UpdateItineraryItemsCommand request, CancellationToken cancellationToken)
        {
            var item = request.Adapt<ItineraryItems>();
            await unitOfWork.ItineraryItems.UpdateItineraryAsync(item);
            return true;
        }
    }
}