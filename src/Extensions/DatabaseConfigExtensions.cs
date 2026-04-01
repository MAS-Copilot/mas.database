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
/// 数据库配置扩展方法
/// </summary>
public static class DatabaseConfigExtensions {
    /// <summary>
    /// 获取数据库操作实例键
    /// </summary>
    /// <param name="config">数据库配置</param>
    /// <returns>唯一实例键</returns>
    /// <exception cref="NotSupportedException"></exception>
    public static string GetInstanceKey(this IDbConfig config) {
        ArgumentNullException.ThrowIfNull(config);

        return config.Type switch {
            DatabaseType.MySql => BuildKey(
                config.Type,
                config.Server,
                config.Port,
                config.DatabaseName,
                config.User),

            DatabaseType.SqlServer => BuildKey(
                config.Type,
                config.Server,
                config.Port,
                config.DatabaseName,
                config.User),

            DatabaseType.PostgreSql => BuildKey(
                config.Type,
                config.Server,
                config.Port,
                config.DatabaseName,
                config.User),

            DatabaseType.Oracle => BuildKey(
                config.Type,
                config.Server,
                config.Port,
                config.DatabaseName,
                config.User),

            DatabaseType.SQLite => BuildKey(
                config.Type,
                config.DatabaseName
            ),

            _ => throw new NotSupportedException($"不支持的数据库类型：{config.Type}")
        };
    }

    private static string BuildKey(DatabaseType type, params object?[] parts) {
        return string.Join("|",
            parts
                .Where(p => p != null && !string.IsNullOrWhiteSpace(p.ToString()))
                .Select(p => Normalize(p!))
                .Prepend(type.ToString()));
    }

    private static string Normalize(object value) {
        return value switch {
            string s => s.Trim().ToLowerInvariant(),
            _ => value.ToString() ?? string.Empty
        };
    }
}
