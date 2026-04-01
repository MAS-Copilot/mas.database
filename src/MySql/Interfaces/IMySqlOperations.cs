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

namespace MAS.Database.MySql;

/// <summary>
/// MySQL 数据库操作接口
/// </summary>
public interface IMySqlOperations : IDbOperations, IDbMetadataOperations {
    /// <summary>
    /// 执行插入操作并返回自增主键 ID
    /// </summary>
    /// <param name="sql">SQL 语句</param>
    /// <param name="parameterSetter">参数设置委托</param>
    /// <param name="token">取消令牌</param>
    /// <returns>新插入记录的主键 ID</returns>
    Task<long> ExecuteInsertAndReturnIdAsync(
        string sql,
        Action<IDbCommand> parameterSetter,
        CancellationToken token = default);
}
