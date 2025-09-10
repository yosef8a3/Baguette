using System.Linq.Expressions;
using Baguette.Domain.SeedWork;

namespace Zaraban.Domain;

public interface IMongoLookupRepository<TDocument> where TDocument : ValueObject
{
    Task<IEnumerable<TDocument>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IEnumerable<TDocument>> FilterBy(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);

    Task<TDocument> FindOneAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);

    Task InsertOneAsync(TDocument document, CancellationToken cancellationToken = default);

    Task DeleteOneAsync(Expression<Func<TDocument, bool>> filterExpression, CancellationToken cancellationToken = default);

    Task UpdateAsync(Expression<Func<TDocument, bool>> filterExpression, TDocument document, CancellationToken cancellationToken = default);

    Task InsertManyAsync(IReadOnlyCollection<TDocument> documents, CancellationToken cancellationToken = default);
}