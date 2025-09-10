using Baguette.Domain;
using Baguette.Domain.SeedWork;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Linq.Expressions;
using Humanizer;

namespace Baguette.Infrastructure.Persistence.Repositories;

public class MongoRepository<TDocument, TK> : IMongoRepository<TDocument, TK> where TDocument : IEntity<TK>
{
    protected IMongoCollection<TDocument> Collection;
    protected readonly IMongoDatabase UnAutoEncryptedMongoDatabase;

    public MongoRepository(IServiceProvider serviceProvider)
    {
        UnAutoEncryptedMongoDatabase = serviceProvider.GetServices<IMongoDatabase>().FirstOrDefault(x => x.Client.Settings.AutoEncryptionOptions == null);
        Collection = UnAutoEncryptedMongoDatabase.GetCollection<TDocument>(GetCollectionName());
    }

    protected virtual string GetCollectionName()
    {
        return typeof(TDocument).Name.ToLower().Pluralize();
    }

    public async Task<IQueryable<TDocument>> GetAllAsync(Func<IQueryable<TDocument>, IQueryable<TDocument>> func = null, CancellationToken cancellationToken = default)
        => func != null ? func(Collection.AsQueryable()) : Collection.AsQueryable();

    // async Task<IList<TDocument>> GetAll(CancellationToken cancellationToken = default)
    // {
    //     return (await Collection.FindAsync(entity => true, cancellationToken: cancellationToken)).ToList();
    // }

    public virtual async Task<IEnumerable<TDocument>> FilterByAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default)
    {
        return (await Collection.FindAsync(filterExpression, cancellationToken: cancellationToken)).ToEnumerable();
    }

    public virtual async Task<TDocument> FindOneAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default)
    {
        return await Collection.Find(filterExpression).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<TDocument> FindByIdAsync(TK id, CancellationToken cancellationToken = default)
    {
        return await Collection.Find(Builders<TDocument>.Filter.Eq("_id", id)).SingleOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<TDocument> InsertOneAsync(TDocument document, CancellationToken cancellationToken = default)
    {
        await Collection.InsertOneAsync(document, cancellationToken: cancellationToken);
        return document;
    }

    public async Task InsertManyAsync(List<TDocument> document, CancellationToken cancellationToken = default)
    {
        await Collection.InsertManyAsync(document, cancellationToken: cancellationToken);
    }

    public virtual async Task<string> UpdateAsync(TDocument document, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TDocument>.Filter.Eq(doc => doc.Id, document.Id);
        var result = await Collection.ReplaceOneAsync(filter, document, cancellationToken: cancellationToken);
        return $"Modified: {result.ModifiedCount} Matched: {result.MatchedCount}";
    }

    public async Task DeleteOneAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default)
    {
        await Collection.FindOneAndDeleteAsync(filterExpression, cancellationToken: cancellationToken);
    }

    public async Task DeleteByIdAsync(TK id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TDocument>.Filter.Eq(doc => doc.Id, id);
        await Collection.FindOneAndDeleteAsync(filter, cancellationToken: cancellationToken);
    }

    public async Task DeleteManyAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default)
    {
        await Collection.DeleteManyAsync(filterExpression, cancellationToken);
    }

    public async Task<long> CountAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default)
    {
        return await Collection.CountDocumentsAsync(filterExpression, cancellationToken: cancellationToken);
    }

    public async Task UpdateManyAsync(Expression<Func<TDocument, bool>> filterExpression, UpdateDefinition<TDocument> update,
        CancellationToken cancellationToken = default)
    {
        await Collection.UpdateManyAsync(filterExpression, update, new UpdateOptions() { IsUpsert = false }, cancellationToken);
    }
}