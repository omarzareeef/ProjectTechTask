
using Domain.Common.Models;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Infrastructure.Repository;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly ApplicationDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;
    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<PaginatedResult<TEntity>> GetPagedListAsync(int pageNumber, int pageSize, Expression<Func<TEntity, bool>> filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, string includeProperties = "")
    {
        IQueryable<TEntity> query = _dbSet;
        
        // Apply Filter
        if (filter != null)
            query = query.Where(filter);
        
        // count after applying filter
        var count = await query.CountAsync();
        
        // order 
        if (orderBy != null)
            query = orderBy(query);
        else
            query = query.OrderBy(x => 1);
        
        // include 
        foreach (var includeProperty in includeProperties.Split
            (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            query = query.Include(includeProperty);
        }

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PaginatedResult<TEntity>.Create(items, count, pageNumber, pageSize);
    }
    public virtual async Task<TEntity> GetByFilterAsync(Expression<Func<TEntity, bool>> filter, string includeProperties = "")
    {
        IQueryable<TEntity> query = _dbSet;

        foreach (var includeProperty in includeProperties.Split
          (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            query = query.Include(includeProperty);
        }

        return await query.FirstOrDefaultAsync(filter);
    }

    public virtual IQueryable<TEntity> GetAll()
    {
        return _dbSet;
    }


    public virtual IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> where)
    {
        return _dbSet.Where(where);
    }

    public async Task<int> ExecuteUpdateAsync(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<SetPropertyCalls<TEntity>, SetPropertyCalls<TEntity>>> setPropertyCalls)
    {
        return await _dbSet
            .Where(predicate)
            .ExecuteUpdateAsync(setPropertyCalls);
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, string includeProperties = "")
    {
        IQueryable<TEntity> query = _dbSet;

        foreach (var includeProperty in includeProperties.Split
          (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            query = query.Include(includeProperty);
        }

        var entity = await query
             .Where(e => e.Id == id)
             .FirstOrDefaultAsync();

        return entity;
    }
    
    public virtual async Task<TEntity> AddAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }
    public virtual void Delete(TEntity entity) => _dbSet.Remove(entity);
    public async Task<bool> Anyasync(Expression<Func<TEntity, bool>> filter) => await _dbSet.AnyAsync(filter);

}
