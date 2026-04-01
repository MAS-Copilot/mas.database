// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Reflection;

namespace MAS.Database;

/// <summary>
/// 实体辅助类，用于操作实体类的元数据
/// </summary>
public static class EntityHelper {
    /// <summary>
    /// 获取实体的主键字段名
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <returns>主键字段名</returns>
    public static string GetPrimaryKey<TEntity>() {
        var keyProperty = typeof(TEntity).GetProperties()
            .FirstOrDefault(prop => prop.GetCustomAttribute<ColumnAttribute>()?.IsPrimaryKey == true);
        return keyProperty?.Name ?? "Id";
    }

    /// <summary>
    /// 获取实体的主键字段名
    /// </summary>
    /// <param name="entityType">实体类型</param>
    /// <returns>主键字段名</returns>
    public static string GetPrimaryKey(Type entityType) {
        var keyProperty = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(prop => prop.GetCustomAttribute<ColumnAttribute>()?.IsPrimaryKey == true);
        return keyProperty?.Name ?? "Id";
    }

    /// <summary>
    /// 获取实体的唯一键字段名
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <returns>唯一键字段名</returns>
    public static string GetUniqueKey<TEntity>() {
        var uniqueProperty = typeof(TEntity).GetProperties()
            .FirstOrDefault(prop => prop.GetCustomAttribute<ColumnAttribute>()?.IsUnique == true);
        return uniqueProperty?.Name ?? throw new InvalidOperationException($"实体 {typeof(TEntity).Name} 未定义唯一键");
    }

    /// <summary>
    /// 获取实体的所有字段（排除指定字段）
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <param name="excludedFields">需要排除的字段名</param>
    /// <returns>剩余字段的集合</returns>
    public static IEnumerable<PropertyInfo> GetPropertiesExcluding<TEntity>(params string[] excludedFields) {
        return typeof(TEntity).GetProperties()
            .Where(p => !excludedFields.Contains(p.Name));
    }

    /// <summary>
    /// 获取实体的组合唯一键
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <returns>组合唯一键列名数组</returns>
    public static IEnumerable<string[]> GetCompositeUniqueKeys<TEntity>() {
        return GetCompositeUniqueKeys(typeof(TEntity));
    }

    /// <summary>
    /// 获取实体的组合唯一键
    /// </summary>
    /// <param name="entityType">实体类型</param>
    /// <returns>组合唯一键列名数组（保留列顺序）</returns>
    public static IEnumerable<string[]> GetCompositeUniqueKeys(Type entityType) {
        var uniqueIndexColumns = entityType
            .GetCustomAttributes<IndexAttribute>(inherit: false)
            .Where(a => a.IsUnique)
            .Select(a => a.Columns)
            .Where(cols => cols != null && cols.Length > 0)
            .Select(NormalizeColumns)
            .Where(cols => cols.Length > 0)
            .GroupBy(cols => string.Join("|", cols).ToLowerInvariant())
            .Select(g => g.First())
            .ToList();

        return uniqueIndexColumns;
    }

    /// <summary>
    /// 获取实体类对应的数据库表名
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <returns>实体类对应的数据库表名</returns>
    public static string GetTableName<TEntity>() {
        var tableAttribute = typeof(TEntity).GetCustomAttribute<TableAttribute>();
        return tableAttribute?.Name ?? typeof(TEntity).Name;
    }

    #region 私有方法

    private static string[] NormalizeColumns(string[] columns) {
        if (columns == null || columns.Length == 0) {
            return [];
        }

        return [.. columns
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())];
    }

    #endregion
}
