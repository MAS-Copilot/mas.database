// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

namespace MAS.Database.DataAccess;

/// <summary>
/// 泛型仓储接口，用于对实体对象进行 CRUD 操作
/// </summary>
public interface IRepository<TEntity> : IRepositoryBase where TEntity : new() {
    /// <summary>
    /// 异步添加一个新的实体对象
    /// </summary>
    /// <param name="entity">要添加的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> AddAsync(TEntity entity);

    /// <summary>
    /// 异步更新一个已存在的实体对象
    /// </summary>
    /// <remarks>通过标注的 <see cref="ColumnAttribute.IsPrimaryKey"/> 进行更新</remarks>
    /// <param name="entity">要更新的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> UpdateAsync(TEntity entity);

    /// <summary>
    /// 异步添加一个新的实体对象，如果唯一键已存在，则执行更新操作
    /// </summary>
    /// <remarks>通过标注的 <see cref="ColumnAttribute.IsUnique"/>，如果存在多个，则使用第一个元素</remarks>
    /// <param name="entity">要添加或更新的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> AddOrUpdateAsync(TEntity entity);

    /// <summary>
    /// 异步删除一个已存在的实体对象
    /// </summary>
    /// <remarks>通过标注的 <see cref="ColumnAttribute.IsPrimaryKey"/> 进行删除</remarks>
    /// <param name="entity">要删除的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> DeleteAsync(TEntity entity);

    /// <summary>
    /// 异步根据自增 Id 获取一个实体对象
    /// </summary>
    /// <param name="id">实体对象的唯一标识符</param>
    /// <returns>异步操作的任务对象，实体或 <see langword="null"/></returns>
    Task<TEntity?> GetByIdAsync(int id);

    /// <summary>
    /// 异步根据指定字段和值获取一个实体对象（返回第一个匹配或 null）
    /// </summary>
    /// <param name="fieldName">查询字段名，与数据库列对应，区分大小写</param>
    /// <param name="value">查询字段的值</param>
    /// <returns>异步操作的任务对象，实体或 <see langword="null"/></returns>
    Task<TEntity?> GetByFieldAsync(string fieldName, object value);

    /// <summary>
    /// 异步获取所有实体对象
    /// </summary>
    /// <returns>表示异步操作的任务对象，任务结果为包含所有实体对象的集合</returns>
    Task<IEnumerable<TEntity>> GetAllAsync();

    /// <summary>
    /// 异步加载表的数据
    /// </summary>
    /// <param name="parameters">查询参数</param>
    /// <returns>异步操作任务，数据列表</returns>
    Task<List<TEntity>> LoadTableDataAsync(TableQueryParameters parameters);

    /// <summary>
    /// 异步获取聚合查询的单个标量值（如SUM、COUNT、AVG等）
    /// </summary>
    /// <typeparam name="TAggregate">聚合结果的类型（如long for COUNT, decimal for SUM）</typeparam>
    /// <param name="parameters">聚合查询参数，包括聚合表达式、分组、条件等</param>
    /// <returns>表示异步操作的任务，包含聚合标量值；如果无结果，返回null</returns>
    Task<TAggregate?> GetAggregateValueAsync<TAggregate>(AggregateQueryParameters parameters);

    /// <summary>
    /// 异步获取聚合查询的结果列表（如GROUP BY后的多行数据）
    /// </summary>
    /// <remarks>每行结果以字典形式返回，键为列名，值为对应数据</remarks>
    /// <param name="parameters">聚合查询参数，包括聚合表达式、分组、条件等</param>
    /// <returns>表示异步操作的任务，包含聚合结果的枚举字典列表</returns>
    Task<IEnumerable<Dictionary<string, object>>> GetAggregateListAsync(AggregateQueryParameters parameters);

    /// <summary>
    /// 异步加载单个数据实体
    /// </summary>
    /// <param name="parameters">查询参数</param>
    /// <returns>异步操作任务，返回单个实体或 <see langword="null"/></returns>
    Task<TEntity?> LoadSingleDataAsync(TableQueryParameters parameters);
}
