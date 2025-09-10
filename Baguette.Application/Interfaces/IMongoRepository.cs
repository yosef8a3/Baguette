using MongoDB.Driver;
using System.Linq.Expressions;
using Baguette.Domain.SeedWork;

namespace Baguette.Domain;

public interface IMongoRepository<TDocument, TK> where TDocument : IEntity<TK>
{
    Task<IEnumerable<TDocument>> FilterByAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);
    
    Task<long> CountAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);

    Task<TDocument> FindOneAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);

    Task<TDocument> FindByIdAsync(TK id, CancellationToken cancellationToken = default);

    Task<TDocument> InsertOneAsync(TDocument document, CancellationToken cancellationToken = default);

    Task InsertManyAsync(List<TDocument> document, CancellationToken cancellationToken = default);

    Task<string> UpdateAsync(TDocument document, CancellationToken cancellationToken = default);

    Task DeleteOneAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);

    Task DeleteByIdAsync(TK id, CancellationToken cancellationToken = default);

    Task DeleteManyAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);

    Task UpdateManyAsync(Expression<Func<TDocument, bool>> filterExpression, UpdateDefinition<TDocument> update, CancellationToken cancellationToken = default);

    Task<IQueryable<TDocument>> GetAllAsync(Func<IQueryable<TDocument>, IQueryable<TDocument>> func = null, CancellationToken cancellationToken = default);
}