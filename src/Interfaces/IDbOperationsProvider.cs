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
/// 数据库操作提供接口
/// </summary>
public interface IDbOperationsProvider {
    /// <summary>
    /// 获取当前已缓存的数据库操作实例数量
    /// </summary>
    int Count { get; }

    /// <summary>
    /// 当数据库实例被创建时触发的事件
    /// </summary>
    event EventHandler<DbOperationsCreatedEventArgs>? DbOperationsCreated;

    /// <summary>
    /// 当数据库实例被移除时触发的事件
    /// </summary>
    event EventHandler<DbOperationsRemovedEventArgs>? DbOperationsRemoved;

    /// <summary>
    /// 判断指定实例标识是否已存在
    /// </summary>
    /// <param name="instanceId">实例标识</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    bool Contains(string instanceId);

    /// <summary>
    /// 判断指定数据库操作实例是否已存在
    /// </summary>
    /// <param name="dbOperations">数据库操作实例</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    bool Contains(IDbOperations dbOperations);

    /// <summary>
    /// 根据配置获取数据库操作实例；如果不存在则创建并缓存
    /// </summary>
    /// <param name="config">数据库配置</param>
    /// <returns>数据库操作实例</returns>
    IDbOperations GetOrCreate(IDbConfig config);

    /// <summary>
    /// 根据配置获取指定类型的数据库操作实例；如果不存在则创建并缓存
    /// </summary>
    /// <typeparam name="TDbOperations">数据库操作类型</typeparam>
    /// <param name="config">数据库配置</param>
    /// <returns>指定类型的数据库操作实例</returns>
    TDbOperations GetOrCreate<TDbOperations>(IDbConfig config) where TDbOperations : class, IDbOperations;

    /// <summary>
    /// 根据实例标识获取已缓存的数据库操作实例
    /// </summary>
    /// <param name="instanceId">实例标识</param>
    /// <returns>数据库操作实例；不存在时返回 null</returns>
    IDbOperations? Get(string instanceId);

    /// <summary>
    /// 根据实例标识获取已缓存的指定类型数据库操作实例
    /// </summary>
    /// <typeparam name="TDbOperations">数据库操作类型</typeparam>
    /// <param name="instanceId">实例标识</param>
    /// <returns>指定类型数据库操作实例；不存在或类型不匹配时返回 null</returns>
    TDbOperations? Get<TDbOperations>(string instanceId) where TDbOperations : class, IDbOperations;

    /// <summary>
    /// 获取当前所有实例标识
    /// </summary>
    /// <returns>实例标识集合快照</returns>
    IReadOnlyCollection<string> GetInstanceIds();

    /// <summary>
    /// 获取当前所有数据库操作实例快照
    /// </summary>
    /// <returns>数据库操作实例集合快照</returns>
    IReadOnlyCollection<IDbOperations> GetAll();

    /// <summary>
    /// 根据实例标识移除数据库操作实例
    /// </summary>
    /// <param name="instanceId">实例标识</param>
    /// <returns>移除成功返回 true，否则返回 false</returns>
    bool Remove(string instanceId);

    /// <summary>
    /// 移除指定数据库操作实例
    /// </summary>
    /// <param name="dbOperations">数据库操作实例</param>
    /// <returns>移除成功返回 true，否则返回 false</returns>
    bool Remove(IDbOperations dbOperations);

    /// <summary>
    /// 清空当前缓存
    /// </summary>
    void Clear();
}
