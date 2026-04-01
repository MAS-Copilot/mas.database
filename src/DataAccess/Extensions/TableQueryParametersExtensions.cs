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
/// <see cref="TableQueryParameters"/> 的 SQL 构建扩展方法
/// </summary>
public static class TableQueryParametersExtensions {
    /// <summary>
    /// 根据表查询参数构建分页查询 SQL
    /// </summary>
    /// <param name="parameters">表查询参数</param>
    /// <param name="type">数据库类型，用于处理不同数据库的 SQL 方言差异</param>
    /// <returns>构建完成的 SELECT 查询 SQL</returns>
    /// <exception cref="ArgumentException">当表名为空时抛出</exception>
    /// <exception cref="NotSupportedException">当数据库类型未支持时抛出</exception>
    public static string BuildSelectSql(this TableQueryParameters parameters, DatabaseType type) {
        if (string.IsNullOrWhiteSpace(parameters.TableName)) {
            throw new ArgumentException("表名不能为空", nameof(parameters));
        }

        string sortColumn = string.IsNullOrWhiteSpace(parameters.SortColumn)
            ? "Id"
            : parameters.SortColumn;

        string sortDirection = parameters.SortDescending ? "DESC" : "ASC";
        string escapedTableName = SqlIdentifierHelper.EscapeIdentifier(parameters.TableName, type);
        string escapedSortColumn = SqlIdentifierHelper.EscapeIdentifier(sortColumn, type);

        var sqlBuilder = new StringBuilder();
        _ = sqlBuilder.Append($"SELECT * FROM {escapedTableName} WHERE 1=1");

        string whereClause = parameters.BuildWhereClause(type);
        if (!string.IsNullOrWhiteSpace(whereClause)) {
            _ = sqlBuilder.Append(whereClause);
        }

        switch (type) {
            case DatabaseType.MySql:
                _ = sqlBuilder.Append($" ORDER BY {escapedSortColumn} {sortDirection}");
                _ = sqlBuilder.Append(" LIMIT @PageSize OFFSET @Offset");
                break;

            default:
                throw new NotSupportedException($"暂不支持的数据库类型：{type}");
        }

        return sqlBuilder.ToString();
    }

    /// <summary>
    /// 根据表查询参数构建 WHERE 条件片段
    /// </summary>
    /// <param name="parameters">表查询参数</param>
    /// <param name="type">数据库类型，用于处理字段标识符转义差异</param>
    /// <returns>拼接后的 WHERE 条件片段；若无任何条件，则返回空字符串</returns>
    /// <exception cref="ArgumentException">当条件表达式不合法，或模糊搜索列为空时抛出</exception>
    /// <exception cref="NotSupportedException">当数据库类型未支持时抛出</exception>
    public static string BuildWhereClause(this TableQueryParameters parameters, DatabaseType type) {
        var whereClauses = new List<string>();

        if (parameters.StartDate.HasValue && !string.IsNullOrWhiteSpace(parameters.DateColumn)) {
            whereClauses.Add($"{SqlIdentifierHelper.EscapeIdentifier(parameters.DateColumn, type)} >= @StartDate");
        }

        if (parameters.EndDate.HasValue && !string.IsNullOrWhiteSpace(parameters.DateColumn)) {
            whereClauses.Add($"{SqlIdentifierHelper.EscapeIdentifier(parameters.DateColumn, type)} <= @EndDate");
        }

        if (string.IsNullOrWhiteSpace(parameters.SearchText)) {
            return whereClauses.Count == 0
                ? string.Empty
                : " AND " + string.Join(" AND ", whereClauses);
        }

        if (parameters.SearchMode == SearchModeType.Condition) {
            if (!QueryHelper.IsValidCondition(parameters.SearchText)) {
                throw new ArgumentException("无效的条件搜索表达式，请使用格式如：ColumnName = 'value' 或 Price > 100", nameof(parameters));
            }

            whereClauses.Add($"({parameters.SearchText})");
        } else if (parameters.SearchMode == SearchModeType.Fuzzy) {
            if (parameters.SearchColumns == null || parameters.SearchColumns.Count == 0) {
                throw new ArgumentException("模糊搜索模式下必须提供 SearchColumns", nameof(parameters));
            }

            var validColumns = parameters.SearchColumns
                .Where(static column => !string.IsNullOrWhiteSpace(column))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (validColumns.Count == 0) {
                throw new ArgumentException("模糊搜索模式下 SearchColumns 不能为空", nameof(parameters));
            }

            string fuzzyCondition = string.Join(" OR ", validColumns.Select(column =>
                $"{SqlIdentifierHelper.EscapeIdentifier(column, type)} LIKE @SearchText"));

            whereClauses.Add($"({fuzzyCondition})");
        }

        return whereClauses.Count == 0
            ? string.Empty
            : " AND " + string.Join(" AND ", whereClauses);
    }
}
