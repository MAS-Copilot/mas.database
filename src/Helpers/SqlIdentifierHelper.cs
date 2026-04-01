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
/// SQL 标识符处理辅助类，用于根据数据库类型对表名、列名等标识符进行转义
/// </summary>
public static class SqlIdentifierHelper {
    /// <summary>
    /// 根据数据库类型对标识符进行转义
    /// </summary>
    /// <param name="identifier">原始标识符，例如表名或列名。</param>
    /// <param name="type">数据库类型。</param>
    /// <returns>转义后的标识符</returns>
    /// <exception cref="ArgumentException">当标识符为空白时抛出</exception>
    /// <exception cref="NotSupportedException">当数据库类型未支持时抛出</exception>
    public static string EscapeIdentifier(string identifier, DatabaseType type) {
        if (string.IsNullOrWhiteSpace(identifier)) {
            throw new ArgumentException("标识符不能为空", nameof(identifier));
        }

        return type switch {
            DatabaseType.MySql => $"`{identifier.Replace("`", "``")}`",
            _ => throw new NotSupportedException($"暂不支持的数据库类型：{type}")
        };
    }
}
