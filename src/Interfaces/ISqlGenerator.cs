// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

namespace MAS.Database;

/// <summary>
/// 实体对象对应 SQL 语句的生成器接口
/// </summary>
public interface ISqlGenerator {
    /// <summary>
    /// 根据实体类型生成创建数据表的 SQL 语句
    /// </summary>
    /// <param name="entityType">实体类型</param>
    /// <returns>创建数据表的 SQL 语句</returns>
    string GenerateCreateTableSql(Type entityType);

    /// <summary>
    /// 根据实体类型和索引特性生成创建索引的 SQL 语句
    /// </summary>
    /// <param name="entityType">实体类型</param>
    /// <param name="indexAttribute">索引特性信息</param>
    /// <returns>创建索引的 SQL 语句</returns>
    string GenerateCreateIndexSql(Type entityType, IndexAttribute indexAttribute);

    /// <summary>
    /// 根据实体对象生成插入数据的 SQL 语句
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <returns>插入数据的 SQL 语句</returns>
    string GenerateInsertSql<TEntity>();

    /// <summary>
    /// 根据实体对象和条件字段生成更新数据的 SQL 语句
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <param name="entity">待更新的实体对象</param>
    /// <param name="conditionFields">用于构造 WHERE 条件的字段名称集合</param>
    /// <returns>更新数据的 SQL 语句</returns>
    string GenerateUpdateSql<TEntity>(TEntity entity, params string[] conditionFields);

    /// <summary>
    /// 根据条件字段生成删除数据的 SQL 语句
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <param name="conditionFields">用于构造 WHERE 条件的字段名称集合</param>
    /// <returns>删除数据的 SQL 语句</returns>
    string GenerateDeleteSql<TEntity>(params string[] conditionFields);

    /// <summary>
    /// 生成查询指定实体对应数据表全部数据的 SQL 语句
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <returns>查询全部数据的 SQL 语句</returns>
    string GenerateSelectAllSql<TEntity>();

    /// <summary>
    /// 根据指定字段生成按字段查询的 SQL 语句
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <param name="fieldName">用于构造 WHERE 条件的字段名称</param>
    /// <returns>按字段查询的 SQL 语句</returns>
    string GenerateSelectByFieldSql<TEntity>(string fieldName);

    /// <summary>
    /// 生成插入或更新数据的 SQL 语句
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <returns>插入或更新数据的 SQL 语句</returns>
    string GenerateUpsertSql<TEntity>();
}
