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
using System.Text.RegularExpressions;

namespace MAS.Database.DataAccess;

/// <summary>
/// 扩展 IDbCommand 的参数添加方法
/// </summary>
public static class DbCommandExtensions {
    /// <summary>
    /// 为 IDbCommand 添加单个参数
    /// </summary>
    /// <param name="command">IDbCommand 实例</param>
    /// <param name="parameterName">参数名称</param>
    /// <param name="value">参数值</param>
    public static void AddParameter(this IDbCommand command, string parameterName, object? value) {
        var parameter = command.CreateParameter();
        parameter.ParameterName = parameterName;
        parameter.Value = value ?? DBNull.Value;
        _ = command.Parameters.Add(parameter);
    }

    /// <summary>
    /// 为 IDbCommand 添加多个参数，使用字典
    /// </summary>
    /// <param name="command">IDbCommand 实例</param>
    /// <param name="parameters">参数键值对集合</param>
    public static void AddParameters(this IDbCommand command, IDictionary<string, object> parameters) {
        foreach (var param in parameters) {
            command.AddParameter(param.Key, param.Value);
        }
    }

    /// <summary>
    /// 为 IDbCommand 添加多个参数，使用元组集合
    /// </summary>
    /// <param name="command">IDbCommand 实例</param>
    /// <param name="parameters">参数元组集合</param>
    public static void AddParameters(this IDbCommand command, IEnumerable<(string Name, object Value)> parameters) {
        foreach ((string name, object value) in parameters) {
            command.AddParameter(name, value);
        }
    }

    /// <summary>
    /// 为 IDbCommand 添加查询参数
    /// </summary>
    /// <param name="command">IDbCommand 实例</param>
    /// <param name="parameters">查询参数</param>
    /// <exception cref="ArgumentException"></exception>
    public static void AddQueryParameters(this IDbCommand command, TableQueryParameters parameters) {
        int pageNumber = Math.Max(parameters.PageNumber, 1);
        int offset = (pageNumber - 1) * parameters.PageSize;

        command.AddParameter("@PageSize", parameters.PageSize);
        command.AddParameter("@Offset", offset);

        if (parameters.StartDate.HasValue && !string.IsNullOrWhiteSpace(parameters.DateColumn)) {
            command.AddParameter("@StartDate", parameters.StartDate.Value);
        }

        if (parameters.EndDate.HasValue && !string.IsNullOrWhiteSpace(parameters.DateColumn)) {
            command.AddParameter("@EndDate", parameters.EndDate.Value);
        }

        if (parameters is AggregateQueryParameters aggParams &&
            !string.IsNullOrWhiteSpace(aggParams.Having)) {
            if (!QueryHelper.IsValidCondition(aggParams.Having)) {
                throw new ArgumentException("Invalid HAVING condition.");
            }

            var (parsedHaving, havingParams) = ParseHavingClause(aggParams.Having);
            aggParams.Having = parsedHaving;
            command.AddParameters(havingParams);
        }
    }

    #region 私有方法

    private static (string ParsedHaving, Dictionary<string, object> Params) ParseHavingClause(string having) {
        if (string.IsNullOrWhiteSpace(having)) {
            return (having, new Dictionary<string, object>());
        }

        var paramsDict = new Dictionary<string, object>();
        int paramIndex = 1;
        string parsed = having;

        var valuePattern = @"('[^']*')|(\b\d+(\.\d+)?\b)";
        var matches = Regex.Matches(having, valuePattern);

        for (int i = matches.Count - 1; i >= 0; i--) {
            Match match = matches[i];
            string valueStr = match.Value;

            object? valueObj = ParseValue(valueStr);
            if (valueObj == null) {
                continue;
            }

            string paramName = $"@HavingValue{paramIndex++}";
            parsed = parsed.Remove(match.Index, match.Length).Insert(match.Index, paramName);
            paramsDict[paramName] = valueObj;
        }

        return (parsed, paramsDict);
    }

    private static object? ParseValue(string valueStr) {
        if (valueStr.StartsWith('\'') && valueStr.EndsWith('\'')) {
            return valueStr[1..^1];
        }

        if (decimal.TryParse(valueStr, out decimal dec)) {
            return dec;
        }

        if (DateTime.TryParse(valueStr, out DateTime date)) {
            return date;
        }

        return null;
    }

    #endregion
}

