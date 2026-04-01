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
/// 数据库操作实例工厂
/// </summary>
public interface IDbOperationsFactory {
    /// <summary>
    /// 根据数据库配置创建数据库操作实例
    /// </summary>
    /// <param name="config">数据库配置实例</param>
    /// <returns>实现了 <see cref="IDbOperations"/> 的实例</returns>
    /// <exception cref="NotSupportedException"></exception>
    IDbOperations Create(IDbConfig config);

    /// <summary>
    /// 根据数据库配置创建数据库操作实例
    /// </summary>
    /// <typeparam name="TDbOperations">要创建的数据库实例</typeparam>
    /// <param name="config">数据库配置实例</param>
    /// <returns>实现了 <see cref="IDbOperations"/> 的实例</returns>
    /// <exception cref="InvalidCastException"></exception>
    /// <exception cref="NotSupportedException"></exception>
    TDbOperations Create<TDbOperations>(IDbConfig config) where TDbOperations : class, IDbOperations;
}
