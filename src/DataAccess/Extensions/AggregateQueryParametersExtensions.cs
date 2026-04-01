// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Text;

namespace MAS.Database.DataAccess;

/// <summary>
/// <see cref="AggregateQueryParameters"/> 的 SQL 构建扩展方法
/// </summary>
public static class AggregateQueryParametersExtensions {
    /// <summary>
    /// 根据聚合查询参数构建聚合查询 SQL
    /// </summary>
    /// <param name="parameters">聚合查询参数</param>
    /// <param name="type">数据库类型，用于处理不同数据库的 SQL 方言差异</param>
    /// <returns>构建完成的聚合查询 SQL</returns>
    /// <exception cref="ArgumentException">当聚合表达式为空，或 HAVING 条件不合法时抛出。</exception>
    /// <exception cref="NotSupportedException">当数据库类型未支持时抛出。</exception>
    public static string BuildAggregateQuery(this AggregateQueryParameters parameters, DatabaseType type) {
        if (string.IsNullOrWhiteSpace(parameters.TableName)) {
            throw new ArgumentException("表名不能为空", nameof(parameters));
        }

        if (string.IsNullOrWhiteSpace(parameters.AggregateExpression)) {
            throw new ArgumentException("AggregateExpression 不能为空", nameof(parameters));
        }

        string escapedTableName = SqlIdentifierHelper.EscapeIdentifier(parameters.TableName, type);

        var sqlBuilder = new StringBuilder();
        _ = sqlBuilder.Append($"SELECT {parameters.AggregateExpression} FROM {escapedTableName} WHERE 1=1");

        string whereClause = parameters.BuildWhereClause(type);
        if (!string.IsNullOrWhiteSpace(whereClause)) {
            _ = sqlBuilder.Append(whereClause);
        }

        if (!string.IsNullOrWhiteSpace(parameters.GroupBy)) {
            string groupByClause = string.Join(", ",
                parameters.GroupBy
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(column => SqlIdentifierHelper.EscapeIdentifier(column, type)));

            _ = sqlBuilder.Append($" GROUP BY {groupByClause}");
        }

        if (!string.IsNullOrWhiteSpace(parameters.Having)) {
            if (!QueryHelper.IsValidCondition(parameters.Having)) {
                throw new ArgumentException("HAVING 条件表达式无效", nameof(parameters));
            }

            _ = sqlBuilder.Append($" HAVING {parameters.Having}");
        }

        if (!string.IsNullOrWhiteSpace(parameters.SortColumn)) {
            string sortDirection = parameters.SortDescending ? "DESC" : "ASC";
            string escapedSortColumn = SqlIdentifierHelper.EscapeIdentifier(parameters.SortColumn, type);
            _ = sqlBuilder.Append($" ORDER BY {escapedSortColumn} {sortDirection}");
        }

        _ = type switch {
            DatabaseType.MySql => sqlBuilder.Append(" LIMIT @PageSize OFFSET @Offset"),
            _ => throw new NotSupportedException($"暂不支持的数据库类型：{type}"),
        };
        return sqlBuilder.ToString();
    }
}
