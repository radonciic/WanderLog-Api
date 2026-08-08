using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using WonderLog.Domain;


namespace WonderLog.Persistance
{
    public class WonderLogDbContext
    {
        private readonly IMongoDatabase _database;

        public WonderLogDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetConnectionString("MongoDb"));
            _database = client.GetDatabase("WonderLogDb");
        }
        public IMongoCollection<Account> Accounts =>
           _database.GetCollection<Account>("Accounts");

        public IMongoCollection<Trip> Trips =>
            _database.GetCollection<Trip>("Trips");

        public IMongoCollection<Destination> Destinations =>
            _database.GetCollection<Destination>("Destinations");

        public IMongoCollection<RoutePoint> RoutePoints =>
            _database.GetCollection<RoutePoint>("RoutePoints");

        public IMongoCollection<ItineraryItems> ItineraryItems => 
            _database.GetCollection<ItineraryItems>("ItineraryItems");

        public IMongoCollection<DailyEntry> DailyEntries =>
           _database.GetCollection<DailyEntry>("DailyEntries");

        public IMongoCollection<Expenses> Expenses =>
        _database.GetCollection<Expenses>("Expenses");

        public IMongoCollection<Like> Likes =>
        _database.GetCollection<Like>("Likes");

        public IMongoCollection<ExchangeRateCache> ExchangeRateCache =>
         _database.GetCollection<ExchangeRateCache>("ExchangeRateCache");
    }
}
