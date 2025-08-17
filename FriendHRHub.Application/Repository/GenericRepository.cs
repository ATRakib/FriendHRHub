using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FriendHRHub.Application.Repository
{
    public class GenericRepository<TPersistent> : IRepository<TPersistent> where TPersistent : class
    {
        private readonly DbContext _dbContext;

        public GenericRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TPersistent>> GetAllAsync(Expression<Func<TPersistent, bool>> filter = null, Func<IQueryable<TPersistent>, IOrderedQueryable<TPersistent>> orderBy = null, int? skip = null, int? take = null, params Expression<Func<TPersistent, object>>[] includeProperties)
        {
            IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
                query = includeProperties.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync();
        }
        public async Task<IEnumerable<TPersistent>> GetManyAsync(Expression<Func<TPersistent, bool>> filter = null, Func<IQueryable<TPersistent>, IOrderedQueryable<TPersistent>> orderBy = null, int? skip = null, int? take = null, params Expression<Func<TPersistent, object>>[] includeProperties)
        {
            IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
                query = includeProperties.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync();
        }
        public async Task<IEnumerable<TPersistent>> GetAllAsync(List<Expression<Func<TPersistent, bool>>> filters, Func<IQueryable<TPersistent>, IOrderedQueryable<TPersistent>> orderBy = null, int? skip = null, int? take = null, params Expression<Func<TPersistent, object>>[] includeProperties)
        {
            IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();

            if (includeProperties != null)
                query = includeProperties.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));

            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<long> CountAsync(List<Expression<Func<TPersistent, bool>>> filters)
        {
            IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();

            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

            }

            return await query.AsNoTracking().CountAsync();
        }

        public async Task<IEnumerable<TPersistent>> GetAllAsync(Expression<Func<TPersistent, object>>[] includeProperties)
        {
            IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();

            if (includeProperties != null)
                query = includeProperties.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<TPersistent>> GetAllAsync()
        {
            try
            {
                IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();
                return await query.ToListAsync();
            }
            catch (Exception ex)
            {

                throw new InvalidOperationException(ex.Message);
            }
            
        }

        public async Task<long> CountAsync(Expression<Func<TPersistent, bool>> filter = null)
        {
            IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();
            return await query.AsNoTracking().CountAsync(filter);
        }

        public async Task<bool> AnyAsync(Expression<Func<TPersistent, bool>> filter)
        {
            IQueryable<TPersistent> query = _dbContext.Set<TPersistent>();
            return await query.AsNoTracking().AnyAsync(filter);
        }

        public async Task<TPersistent> FindAsync(Expression<Func<TPersistent, bool>> predicate, params Expression<Func<TPersistent, object>>[] includeProperties)
        {
            var query = _dbContext.Set<TPersistent>().Where(predicate);
            if (includeProperties != null)
                query = includeProperties.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));
            return await query.FirstOrDefaultAsync();
        }

        public async Task<TPersistent> FindAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<TPersistent>().FindAsync(id);
        }

        public async Task<TPersistent> FindAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<TPersistent>().FindAsync(id);
        }

        public async Task<TPersistent> FindAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<TPersistent>().FindAsync(id);
        }

        public async Task<TPersistent> FindAsync(string id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<TPersistent>().FindAsync(id);
        }

        public async Task AddAsync(TPersistent entity, CancellationToken cancellationToken = default)
        {
            await _dbContext.Set<TPersistent>().AddAsync(entity);
        }

        public async Task AddAsync(IEnumerable<TPersistent> entities, CancellationToken cancellationToken = default)
        {
            foreach (var entitiy in entities)
            {
                await _dbContext.Set<TPersistent>().AddAsync(entitiy);
            }
        }

        public async Task UpdateAsync(TPersistent entity, CancellationToken cancellationToken = default)
        {
            await Task.Run(() =>
            {

                _dbContext.Entry(entity).State = EntityState.Detached;
                _dbContext.Set<TPersistent>().Update(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            });
        }

        public async Task Delete(long id, CancellationToken cancellationToken = default)
        {
            var persistent = await _dbContext.Set<TPersistent>().FindAsync(id);
            await DeleteCommon(persistent);
        }

        private async Task DeleteCommon(TPersistent persistent)
        {
            await Task.Run(() =>
            {
                _dbContext.Remove(persistent);
            });
        }

        public async Task Delete(int id, CancellationToken cancellationToken = default)
        {
            var persistent = await _dbContext.Set<TPersistent>().FindAsync(id);
            await Task.Run(() =>
            {
                _dbContext.Remove(persistent);
            });
        }

        public async Task Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var persistent = await _dbContext.Set<TPersistent>().FindAsync(id);
            await DeleteCommon(persistent);
        }

        public async Task Delete(string id, CancellationToken cancellationToken = default)
        {
            var persistent = await _dbContext.Set<TPersistent>().FindAsync(id);
            await DeleteCommon(persistent);
        }

        public async Task Delete(Expression<Func<TPersistent, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var entities = _dbContext.Set<TPersistent>().Where(predicate).ToList();
            foreach (var entity in entities)
            {
                await Task.Run(() =>
                {
                    _dbContext.Remove(entity);
                });
            }
        }

        public async Task ExecuteStoredProcedure(string procedureName, Object[] parammValues)
        {
            //var context = new SchoolContext();

            //context.Database.ExecuteSqlCommand("(CreateStudents @p0, @p1", parameters: new[] { "Bill", "Gates" });
            StringBuilder sbProcedure = new StringBuilder();
            sbProcedure.Append("CALL " + procedureName);

            if (parammValues.Length > 0)
            {
                sbProcedure.Append("(");
            }
            for (int i = 0; i < parammValues.Length; i++)
            {
                sbProcedure.Append("@p" + i);
                if (i != (parammValues.Length - 1))
                {
                    sbProcedure.Append(",");
                }
                else
                {
                    sbProcedure.Append(")");
                }
            }
            try
            {
                //await _dbContext.Database.ExecuteSqlRawAsync(sbProcedure.ToString(), parameters: parammValues);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }

            //await _dbContext.Database.ExecuteSqlRawAsync("CALL " + procedureName + "(@p0, @p1, @p2)", parameters: new[] { parammValues[0], parammValues[1], parammValues[2] });

        }
    }
}
