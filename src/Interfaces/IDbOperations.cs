// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Data;

namespace MAS.Database;

/// <summary>
/// 数据库操作的核心接口
/// </summary>
public interface IDbOperations {
    /// <summary>
    /// 获取当前数据库配置
    /// </summary>
    IDbConfig Configuration { get; }

    #region 连接管理

    /// <summary>
    /// 异步测试数据库连接是否可用
    /// </summary>
    /// <param name="token">取消令牌</param>
    /// <returns>连接可用返回 true，否则返回 false</returns>
    Task<bool> TestDatabaseConnectionAsync(CancellationToken token = default);

    /// <summary>
    /// 异步验证数据库连接
    /// </summary>
    /// <remarks>
    /// 若连接失败将抛出异常，用于需要明确错误原因的场景
    /// </remarks>
    /// <param name="token">取消令牌</param>
    /// <exception cref="Exception">连接失败时抛出异常</exception>
    Task VerifyDatabaseConnectionAsync(CancellationToken token = default);

    #endregion

    #region 事务管理

    /// <summary>
    /// 异步开启数据库事务
    /// </summary>
    /// <param name="token">取消令牌</param>
    /// <returns>数据库事务对象</returns>
    Task<IDbTransaction> BeginTransactionAsync(CancellationToken token = default);

    /// <summary>
    /// 提交事务
    /// </summary>
    /// <param name="transaction">事务对象</param>
    /// <exception cref="ArgumentNullException">事务为空</exception>
    /// <exception cref="InvalidOperationException">事务连接无效</exception>
    void CommitTransaction(IDbTransaction transaction);

    /// <summary>
    /// 回滚事务
    /// </summary>
    /// <param name="transaction">事务对象</param>
    /// <exception cref="ArgumentNullException">事务为空</exception>
    /// <exception cref="InvalidOperationException">事务连接无效</exception>
    void RollbackTransaction(IDbTransaction transaction);

    /// <summary>
    /// 在事务中执行指定操作（自动提交或回滚）
    /// </summary>
    /// <param name="transactionWork">事务执行委托</param>
    /// <param name="token">取消令牌</param>
    /// <remarks>
    /// 若执行过程中发生异常，将自动回滚事务
    /// </remarks>
    Task ExecuteInTransactionAsync(
        Func<IDbTransaction, Task> transactionWork,
        CancellationToken token = default);

    #endregion

    #region 命令执行

    /// <summary>
    /// 执行无返回结果的数据库命令（如 INSERT / UPDATE / DELETE）
    /// </summary>
    /// <param name="sql">SQL 语句</param>
    /// <param name="token">取消令牌</param>
    /// <returns>受影响的行数</returns>
    Task<int> ExecuteCommandAsync(string sql, CancellationToken token = default);

    /// <summary>
    /// 执行带参数的数据库命令
    /// </summary>
    /// <param name="sql">SQL 语句</param>
    /// <param name="parameterSetter">参数设置委托</param>
    /// <param name="token">取消令牌</param>
    /// <returns>受影响的行数</returns>
    Task<int> ExecuteCommandAsync(
        string sql,
        Action<IDbCommand> parameterSetter,
        CancellationToken token = default);

    /// <summary>
    /// 在指定事务中执行带参数的数据库命令
    /// </summary>
    /// <param name="sql">SQL 语句</param>
    /// <param name="parameterSetter">参数设置委托</param>
    /// <param name="transaction">事务对象</param>
    /// <param name="token">取消令牌</param>
    /// <returns>受影响的行数</returns>
    Task<int> ExecuteCommandAsync(
        string sql,
        Action<IDbCommand> parameterSetter,
        IDbTransaction transaction,
        CancellationToken token = default);

    /// <summary>
    /// 执行标量查询（返回单个值）
    /// </summary>
    /// <typeparam name="T">返回值类型</typeparam>
    /// <param name="sql">SQL 语句</param>
    /// <param name="parameterSetter">参数设置委托</param>
    /// <param name="token">取消令牌</param>
    /// <returns>查询结果</returns>
    Task<T> ExecuteScalarAsync<T>(
        string sql,
        Action<IDbCommand>? parameterSetter = null,
        CancellationToken token = default);

    #endregion

    #region 查询操作

    /// <summary>
    /// 执行查询并映射为实体集合
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    /// <param name="sql">SQL 语句</param>
    /// <param name="selector">数据映射委托</param>
    /// <param name="token">取消令牌</param>
    /// <returns>实体集合</returns>
    Task<List<T>> ExecuteQueryAsync<T>(
        string sql,
        Func<IDataReader, T> selector,
        CancellationToken token = default);

    /// <summary>
    /// 执行带参数的查询并映射为实体集合
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    /// <param name="sql">SQL 语句</param>
    /// <param name="parameterSetter">参数设置委托</param>
    /// <param name="selector">数据映射委托</param>
    /// <param name="token">取消令牌</param>
    /// <returns>实体集合</returns>
    Task<List<T>> ExecuteQueryAsync<T>(
        string sql,
        Action<IDbCommand> parameterSetter,
        Func<IDataReader, T> selector,
        CancellationToken token = default);

    /// <summary>
    /// 执行查询并返回单个实体（或 null）
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    /// <param name="sql">SQL 语句</param>
    /// <param name="selector">数据映射委托</param>
    /// <param name="parameterSetter">参数设置委托</param>
    /// <param name="token">取消令牌</param>
    /// <returns>单个实体或 null</returns>
    Task<T?> ExecuteSingleRowAsync<T>(
        string sql,
        Func<IDataReader, T> selector,
        Action<IDbCommand>? parameterSetter = null,
        CancellationToken token = default);

    #endregion
}
