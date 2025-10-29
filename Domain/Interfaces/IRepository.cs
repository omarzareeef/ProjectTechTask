
using Domain.Common.Models;
using Domain.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace Domain.Interfaces;

public interface IRepository<TEntity> where TEntity : class
{
    Task<PaginatedResult<TEntity>> GetPagedListAsync(int pageNumber, int pageSize, Expression<Func<TEntity, bool>> filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, string includeProperties = "");
    Task<TEntity> GetByFilterAsync(Expression<Func<TEntity, bool>> filter, string includeProperties = "");
    IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> where);
    IQueryable<TEntity> GetAll();
    Task<int> ExecuteUpdateAsync(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<SetPropertyCalls<TEntity>, SetPropertyCalls<TEntity>>> setPropertyCalls);
    Task<TEntity?> GetByIdAsync(Guid id, string includeProperties = "");
    Task<TEntity> AddAsync(TEntity entity);
    void Delete(TEntity entity);
    Task<bool> Anyasync(Expression<Func<TEntity, bool>> filter);
}
