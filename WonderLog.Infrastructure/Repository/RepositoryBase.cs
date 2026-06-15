using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using WonderLog.Domain;
using WonderLog.Infrastructure.Settings;

namespace WonderLog.Infrastructure
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        public readonly IMongoCollection<T> _collection;
        protected readonly IMongoDatabase _database; //
        public RepositoryBase(IOptions<MongoDbSettings> settings)
        {

            // ... inside your RepositoryBase constructor, before creating the client:
            //BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            var client = new MongoClient(settings.Value.ConnectionString);
            // Instance of Mongo Client
            _database = client.GetDatabase(settings.Value.DatabaseName); // dodato

            // Database instance
            var database = client.GetDatabase(settings.Value.DatabaseName);

            // Collection from the database
            _collection = database.GetCollection<T>(typeof(T).Name);
        }

        // Retrieves all documents from the collection
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            // Find all documents and convert the result to a list
            return await _collection.Find(_ => true).ToListAsync();
        }

        // Retrieves a single document by its ID
        //public async Task<T?> GetByIdAsync(string id)
        //{
        //    // Convert the string 'id' to an ObjectId before querying
        //    var objectId = new ObjectId(id);

        //    // Find the document where the '_id' matches the provided ObjectId
        //    return await _collection.Find(Builders<T>.Filter.Eq("_id", objectId)).FirstOrDefaultAsync();
        //}

        public async Task<T?> GetByIdAsync(string id)
        {
            var guid = Guid.Parse(id);
            return await _collection.Find(Builders<T>.Filter.Eq("_id", guid)).FirstOrDefaultAsync();
        }


        // Inserts a new document into the collection
        public async Task CreateAsync(T entity)
        {
            // Add the provided entity to the collection
            await _collection.InsertOneAsync(entity);
        }

        //// Updates an existing document by its ID
        //public async Task UpdateAsync(string id, T entity)
        //{
        //    // Convert the string 'id' to an ObjectId before querying
        //    var objectId = new ObjectId(id);

        //    // Replace the document where the '_id' matches the provided ID with the new entity
        //    await _collection.ReplaceOneAsync(Builders<T>.Filter.Eq("_id", objectId), entity);
        //}

        // Drugi nacin 
        public async Task UpdateAsync(string id, T entity)
        {        
            await _collection.ReplaceOneAsync(
                Builders<T>.Filter.Eq("_id", id), // bez ObjectId konverzije
                entity
            );
        }

        // Deletes a document by its ID
        public async Task DeleteAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("_id", id);
            await _collection.DeleteOneAsync(filter);
            // Remove the document where the '_id' matches the provided ID
            //await _collection.DeleteOneAsync(Builders<T>.Filter.Eq("_id", objectId));
        }
       
    }
}


