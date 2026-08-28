using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;
using WonderLog.Application.Dto.Trips;
using WonderLog.Domain;
namespace WonderLog.Application.Trips.Query
{
    public class TripFeedQuery : IRequest<List<TripFeedDto>> {
    
    }
    public class TripFeedQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<TripFeedQuery, List<TripFeedDto>>
    {
        public async Task<List<TripFeedDto>> Handle(TripFeedQuery request, CancellationToken ct)
        {
            var trips = await unitOfWork.Trips.GetAllTripsAsync();
            var tripIds = trips.Select(t => t.Id).ToList();

            var accountIds = trips.Select(t => t.AccountId).Distinct().ToList();
            var accounts = await unitOfWork.Accounts.GetAccountsByIdsAsync(accountIds);
            var accountMap = accounts.ToDictionary(a => a.Id);

            var destinations = await unitOfWork.Destinations.GetDestinationsByTripIdsAsync(tripIds);
            var destinationIds = destinations.Select(d => d.Id).ToList();


            var itineraryItems = await unitOfWork.ItineraryItems.GetItineraryItemsByDestinationIdsAsync(destinationIds);
            var itineraryByDestination = itineraryItems
                .GroupBy(i => i.DestinationId)
                .ToDictionary(g => g.Key, g => g.Select(i => i.Adapt<ItineraryDto>()).ToList());
          
            var destinationsByTrip = destinations
                .GroupBy(d => d.TripId)
                .ToDictionary(g => g.Key, g => g.Select(d =>
                {
                    var dDto = d.Adapt<DestinationDto>();
                    dDto.ItineraryItems = itineraryByDestination.TryGetValue(d.Id, out var items) ? items : new();
                    return dDto;
                }).OrderBy(d => d.Order).ToList());

            var dailyEntries = await unitOfWork.DailyEntries.GetDailyEntriesByTripIdsAsync(tripIds);
            var random = new Random();
            var coverPhotoByTrip = dailyEntries
                .GroupBy(d => d.TripId)
                .ToDictionary(g => g.Key, g =>
                {
                    var allPhotos = g.SelectMany(d => d.Photos ?? new List<DailyEntryPhoto>()).ToList();
                    return allPhotos.Any() ? allPhotos[random.Next(allPhotos.Count)].Url : null;
                });

            var likes = await unitOfWork.Likes.GetAllLikesByTripIdsAsync(tripIds);
            var likesByTrip = likes
                .GroupBy(l => l.TripId)
                .ToDictionary(g => g.Key, g => g.Select(l => l.Adapt<LikeDto>()).ToList());

            var comments = await unitOfWork.Comments.GetAllCommentsByTripIdsAsync(tripIds);
            var commentsByTrip = comments
                .GroupBy(c => c.TripId)
                .ToDictionary(g => g.Key, g => g.Select(c =>
                {
                    var cDto = c.Adapt<CommentDto>();
                    if (accountMap.TryGetValue(c.AccountId, out var commentAcc))
                    {
                        cDto.AccountFirstName = commentAcc.FirstName;
                        cDto.AccountLastName = commentAcc.LastName;
                    }
                    return cDto;
                }).ToList());

            return trips.Select(t =>
            {
                var dto = t.Adapt<TripFeedDto>();
                if (accountMap.TryGetValue(t.AccountId, out var acc))
                {
                    dto.AccountFirstName = acc.FirstName;
                    dto.AccountLastName = acc.LastName;
                }
                dto.Destinations = destinationsByTrip.TryGetValue(t.Id, out var dests) ? dests : new();
                dto.Likes = likesByTrip.TryGetValue(t.Id, out var lks) ? lks : new();
                dto.Comments = commentsByTrip.TryGetValue(t.Id, out var cmts) ? cmts : new();
                dto.CoverPhotoUrl = coverPhotoByTrip.TryGetValue(t.Id, out var url) ? url : null;
                return dto;
            }).ToList();
        }
    }
}