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
/// 非泛型仓储基本接口，用于对实体对象进行CRUD操作
/// </summary>
public interface IRepositoryBase {
    /// <summary>
    /// 异步添加一个新的实体对象
    /// </summary>
    /// <param name="entity">要添加的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> AddAsync(object entity);

    /// <summary>
    /// 异步添加或更新一个实体对象
    /// 如果对象已存在则执行更新操作，否则执行添加操作
    /// </summary>
    /// <remarks>通过标注的 <see cref="ColumnAttribute.IsUnique"/>，如果存在多个，则使用第一个元素</remarks>
    /// <param name="entity">要添加或更新的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> AddOrUpdateAsync(object entity);

    /// <summary>
    /// 异步删除一个实体对象
    /// </summary>
    /// <remarks>通过标注的 <see cref="ColumnAttribute.IsPrimaryKey"/> 进行删除</remarks>
    /// <param name="entity">要删除的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> DeleteAsync(object entity);

    /// <summary>
    /// 异步获取所有实体对象
    /// </summary>
    /// <returns>表示异步操作的任务对象，任务结果为包含所有实体对象的集合</returns>
    Task<IEnumerable<object>> GetAllObjectAsync();

    /// <summary>
    /// 异步根据自增 Id 获取一个实体对象
    /// </summary>
    /// <param name="id">实体对象的唯一标识符</param>
    /// <returns>异步操作的任务对象，对象或 <see langword="null"/></returns>
    Task<object?> GetByIdObjectAsync(int id);

    /// <summary>
    /// 异步根据指定字段和值获取一个实体对象（返回第一个匹配或 null）
    /// </summary>
    /// <param name="fieldName">查询字段名，与数据库列对应，区分大小写</param>
    /// <param name="value">查询字段的值</param>
    /// <returns>异步操作的任务对象，实体或 <see langword="null"/></returns>
    Task<object?> GetByFieldObjectAsync(string fieldName, object value);

    /// <summary>
    /// 异步加载表数据
    /// </summary>
    /// <param name="parameters">查询参数</param>
    /// <returns>异步操作任务，数据列表</returns>
    Task<List<object>> LoadTableDataObjectAsync(TableQueryParameters parameters);

    /// <summary>
    /// 异步更新一个已存在的实体对象
    /// </summary>
    /// <remarks>通过标注的 <see cref="ColumnAttribute.IsPrimaryKey"/> 进行更新</remarks>
    /// <param name="entity">要更新的实体对象</param>
    /// <returns>异步操作任务结果，受影响的行数</returns>
    Task<int> UpdateObjectAsync(object entity);

    /// <summary>
    /// 异步获取表的总记录数
    /// </summary>
    /// <returns>异步操作任务，总记录数</returns>
    Task<long> GetTotalRecordsAsync();
}
