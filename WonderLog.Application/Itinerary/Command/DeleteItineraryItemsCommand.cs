using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application.Itinerary.Command
{
    public class DeleteItineraryItemsCommand : IRequest<bool> 
    {
        public Guid Id { get; set; }    
    }
    public class DeleteItineraryItemsCommandHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteItineraryItemsCommand, bool>
    {
        public async Task<bool> Handle(
            DeleteItineraryItemsCommand request,
            CancellationToken cancellationToken)
        {
            await unitOfWork.ItineraryItems.DeleteItineraryAsync(request.Id);

            return true;
        }
    }
}
