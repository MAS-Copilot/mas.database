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
/// 处理数据库元数据的操作接口
/// </summary>
public interface IDbMetadataOperations {
    /// <summary>
    /// 异步获取所有表的名称
    /// </summary>
    /// <returns>包含所有表名的列表</returns>
    Task<List<string>> GetAllTableNamesAsync();

    /// <summary>
    /// 异步获取所有视图的名称
    /// </summary>
    /// <returns>包含所有视图名的列表</returns>
    Task<List<string>> GetAllViewNamesAsync();

    /// <summary>
    /// 异步获取所有存储过程的名称
    /// </summary>
    /// <returns>包含所有存储过程名的列表</returns>
    Task<List<string>> GetAllStoredProceduresAsync();

    /// <summary>
    /// 异步获取所有函数的名称
    /// </summary>
    /// <returns>包含所有函数名的列表</returns>
    Task<List<string>> GetAllFunctionsAsync();
}
