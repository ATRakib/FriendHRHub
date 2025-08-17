using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FriendHRHub.Application.Repository
{
    public interface IRepository<TPersistent> where TPersistent : class
    {
        Task AddAsync(TPersistent entity, CancellationToken cancellationToken = default);

        Task AddAsync(IEnumerable<TPersistent> entities, CancellationToken cancellationToken = default);

        Task UpdateAsync(TPersistent entity, CancellationToken cancellationToken = default);

        Task Delete(long id, CancellationToken cancellationToken = default);

        Task Delete(int id, CancellationToken cancellationToken = default);

        Task Delete(Guid id, CancellationToken cancellationToken = default);

        Task Delete(string id, CancellationToken cancellationToken = default);

        Task Delete(Expression<Func<TPersistent, bool>> predicate, CancellationToken cancellationToken = default);

        Task<IEnumerable<TPersistent>> GetAllAsync(Expression<Func<TPersistent, bool>> filter = null, Func<IQueryable<TPersistent>, IOrderedQueryable<TPersistent>> orderBy = null, int? skip = default, int? take = default, params Expression<Func<TPersistent, object>>[] includeProperties);
        Task<IEnumerable<TPersistent>> GetAllAsync(List<Expression<Func<TPersistent, bool>>> filters = null, Func<IQueryable<TPersistent>, IOrderedQueryable<TPersistent>> orderBy = null, int? skip = default, int? take = default, params Expression<Func<TPersistent, object>>[] includeProperties);

        Task<IEnumerable<TPersistent>> GetManyAsync(Expression<Func<TPersistent, bool>> filter = null, Func<IQueryable<TPersistent>, IOrderedQueryable<TPersistent>> orderBy = null, int? skip = default, int? take = default, params Expression<Func<TPersistent, object>>[] includeProperties);

        Task<IEnumerable<TPersistent>> GetAllAsync(params Expression<Func<TPersistent, object>>[] includeProperties);

        Task<IEnumerable<TPersistent>> GetAllAsync();

        Task<bool> AnyAsync(Expression<Func<TPersistent, bool>> filter);

        Task<long> CountAsync(Expression<Func<TPersistent, bool>> filter = null);
        Task<long> CountAsync(List<Expression<Func<TPersistent, bool>>> filters);


        Task<TPersistent> FindAsync(Expression<Func<TPersistent, bool>> predicate, params Expression<Func<TPersistent, object>>[] includeProperties);

        Task<TPersistent> FindAsync(long id, CancellationToken cancellationToken = default);

        Task<TPersistent> FindAsync(int id, CancellationToken cancellationToken = default);

        Task<TPersistent> FindAsync(Guid id, CancellationToken cancellationToken = default);

        Task<TPersistent> FindAsync(string id, CancellationToken cancellationToken = default);

        Task ExecuteStoredProcedure(string procedureName, Object[] parammValues);
    }
}
