using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PrinterCommon.Models.DbModel;

namespace PrinterUtility.Db;

public class BaseServiceAsync<T, TId>(IFreeSql dbContext)
    where T : BaseEntity<TId>, new()
{
    public readonly IFreeSql DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    // 构造函数传入数据库上下文并进行 null 检查

    /// <summary>
    ///     创建新实例，返回自增id
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task<int> CreateByIdentity(T entity)
    {
        var id = (int)await DbContext.Insert(entity).ExecuteIdentityAsync();
        return id;
    }

    /// <summary>
    ///     创建新实例
    /// </summary>
    /// <param name="entity"></param>
    /// <returns>返回执行成功的行数</returns>
    public async Task<int> Create(T entity)
    {
        return await DbContext.Insert(entity).ExecuteAffrowsAsync();
    }

    /// <summary>
    ///     创建新实例
    /// </summary>
    /// <param name="entity"></param>
    /// <returns>返回执行成功的行数</returns>
    public async Task<long> CreateIdentity(T entity)
    {
        return await DbContext.Insert(entity).ExecuteIdentityAsync();
    }



    /// <summary>
    ///     批量创建新实例
    /// </summary>
    /// <param name="entitys"></param>
    /// <returns>返回执行成功的行数</returns>
    public async Task<int> BatchCreate(List<T> entitys)
    {
        return await DbContext.Insert(entitys).ExecuteAffrowsAsync();
    }

    /// <summary>
    ///     插入或更新单个实体
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task<int> InsertOrUpdate(T entity)
    {
        return await DbContext.InsertOrUpdate<T>().SetSource(entity).ExecuteAffrowsAsync();
    }

    public async Task<int> Update(T entity)
    {
        return await DbContext.Update<T>()
            .SetSourceIgnore(entity, x =>
            {
                if (x is string value) return string.IsNullOrEmpty(value);
                return x == null;
            })
            .ExecuteAffrowsAsync();
    }

    /// <summary>
    ///     插入或更新多个实体
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    public async Task InsertOrUpdate(List<T> entities)
    {
        await DbContext.InsertOrUpdate<T>().SetSource(entities).ExecuteAffrowsAsync();
    }


    /// <summary>
    ///     删除操作
    /// </summary>
    /// <param name="softDelete"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task DeleteById(TId id, bool softDelete = true)
    {
        if (softDelete)
            await DbContext.Update<T>(id).Set(x => x.Deleted, true).ExecuteAffrowsAsync();
        else
            await DbContext.Delete<T>(id).ExecuteAffrowsAsync();
    }

    /// <summary>
    ///     删除操作
    /// </summary>
    /// <param name="softDelete"></param>
    /// <param name="ids"></param>
    /// <returns></returns>
    public async Task DeleteByIds(bool softDelete = true, params TId[] ids)
    {
        if (softDelete)
            await DbContext.Update<T>(ids).Set(x => x.Deleted, true).ExecuteAffrowsAsync();
        else
            await DbContext.Delete<T>(ids).ExecuteAffrowsAsync();
    }

    public async Task<bool> AnyIdAsync(TId id)
    {
        return await dbContext.Select<T>().Where(e => Equals(e.Id, id)).AnyAsync();
    }

    public async Task<T> GetByIdAsync(TId id)
    {
        return await dbContext.Select<T>().Where(e => Equals(e.Id, id)).FirstAsync();
    }

    public async Task<ICollection<T>> GetByIdsAsync(ICollection<TId> ids)
    {
        return await dbContext.Select<T>().Where(e => ids.Contains(e.Id)).ToListAsync<T>();
    }

    public async Task<List<T>> ListByIdsAsync(ICollection<TId> ids)
    {
        return await dbContext.Select<T>().Where(e => ids.Contains(e.Id)).ToListAsync<T>();
    }


    /// <summary>
    ///     清空所有数据（软删除）
    /// </summary>
    /// <param name="softDelete">是否软删除 默认是</param>
    /// <returns></returns>
    public async Task Clear(bool softDelete = true)
    {
        if (softDelete)
            await DbContext.Update<T>().Where(x => true).Set(x => x.Deleted, true).ExecuteAffrowsAsync();
        else
            await DbContext.Delete<T>().DisableGlobalFilter().Where(x => true).ExecuteAffrowsAsync();
    }

    /// <summary>
    ///     分页数据
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public async Task<List<T>> GetPagedList(int pageNumber, int pageSize)
    {
        return await DbContext.Select<T>()
            .Where(x => !x.Deleted)
            .Page(pageNumber, pageSize)
            .ToListAsync();
    }


    /// <summary>
    ///     所有数据
    /// </summary>
    /// <returns></returns>
    public async Task<List<T>> ListAll()
    {
        return await DbContext.Select<T>()
            .Where(x => !x.Deleted)
            .ToListAsync();
    }

    ///// <summary>
    ///// 事务
    ///// </summary>
    ///// <param name="action"></param>
    ///// <returns></returns>
    //public async Task TransactionalAction(Func<IFreeSql, Task> action)
    //{
    //    using var transaction = DbContext.CreateUnitOfWork();
    //    try
    //    {
    //        await action(DbContext);
    //        transaction.Commit();
    //    }
    //    catch
    //    {
    //        transaction.Rollback();
    //    }
    //}

    public async Task<List<T>> SelectWithSql(string sql)
    {
        return await DbContext.Select<T>()
            .WithSql(sql)
            .ToListAsync();
    }
}