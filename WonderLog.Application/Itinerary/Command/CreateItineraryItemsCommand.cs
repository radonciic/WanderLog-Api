using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class CreateItineraryItemsCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public Destination? Destination { get; set; }
        public Guid? DestinationId { get; set; }
        public string? Type { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? DurationTime { get; set; } // da se razjasni
        public decimal? EstimatedCost { get; set; }

        public string? Notes { get; set; }
        public string? Url { get; set; }
        public string? ReservationNum { get; set; }
    }

        public class CreateItineraryItemsCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateItineraryItemsCommand, bool>
        {
            public async Task<bool> Handle(CreateItineraryItemsCommand request, CancellationToken cancellationToken)
            {
                var item = request.Adapt<ItineraryItems>();
                await unitOfWork.ItineraryItems.CreateItineraryAsync(item);

                return true;
            }

        }
    }

