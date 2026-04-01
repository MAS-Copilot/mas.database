// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

namespace MAS.Database.MySql;

/// <summary>
/// MySQL 元数据查询语句
/// </summary>
internal static class MySqlMetadataQueries {
    /// <summary>
    /// 获取所有表的名称
    /// </summary>
    public const string GET_ALL_TABLE_NAMES = @"
        SELECT table_name
        FROM information_schema.tables
        WHERE table_schema = @DatabaseName
          AND table_type = 'BASE TABLE'
        ORDER BY table_name;
    ";

    /// <summary>
    /// 获取所有视图的名称
    /// </summary>
    public const string GET_ALL_VIEW_NAMES = @"
        SELECT table_name
        FROM information_schema.views
        WHERE table_schema = @DatabaseName
        ORDER BY table_name;
    ";

    /// <summary>
    /// 获取所有存储过程的名称
    /// </summary>
    public const string GET_ALL_STORED_PROCEDURES = @"
        SELECT routine_name
        FROM information_schema.routines
        WHERE routine_schema = @DatabaseName
          AND routine_type = 'PROCEDURE'
        ORDER BY routine_name;
    ";

    /// <summary>
    /// 获取所有函数的名称
    /// </summary>
    public const string GET_ALL_FUNCTIONS = @"
        SELECT routine_name
        FROM information_schema.routines
        WHERE routine_schema = @DatabaseName
          AND routine_type = 'FUNCTION'
        ORDER BY routine_name;
    ";

    /// <summary>
    /// 检查特定表上的特定索引是否存在
    /// </summary>
    public const string CHECK_INDEX_EXISTS = @"
        SELECT COUNT(*)
        FROM information_schema.statistics
        WHERE table_schema = @DatabaseName
          AND table_name = @TableName
          AND index_name = @IndexName;
    ";
}
