// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Text.RegularExpressions;

namespace MAS.Database;

/// <summary>
/// 参数帮助类，提供查询条件验证功能
/// </summary>
public static class QueryHelper {
    /// <summary>
    /// 验证条件表达式是否有效，支持简单列或聚合函数
    /// </summary>
    /// <param name="searchText">条件字符串</param>
    /// <remarks>
    /// <para>
    /// 支持格式如：Column > 100, SUM(Col) = 'value', Col IS NULL, 或链式 AND/OR
    /// </para>
    /// 聚合函数左侧，如 COUNT(*) > 10
    /// <para>
    /// 注意：这不是完整的SQL解析器，仅基本验证以防明显错误    
    /// </para>
    /// </remarks>
    /// <returns>如果有效，返回true；否则false</returns>    
    public static bool IsValidCondition(string searchText) {
        if (string.IsNullOrWhiteSpace(searchText)) {
            return false;
        }

        var pattern = @"^\s*(?:\w+\([^\)]*\)|\w+)\s*((=|>|<|>=|<=|<>|LIKE)\s*('[^']*'|\d+(\.\d+)?)|IS\s+(NOT\s+)?NULL)\s*(AND|OR\s+(?:\w+\([^\)]*\)|\w+)\s*((=|>|<|>=|<=|<>|LIKE)\s*('[^']*'|\d+(\.\d+)?)|IS\s+(NOT\s+)?NULL)\s*)*$";
        return Regex.IsMatch(searchText.Trim(), pattern, RegexOptions.IgnoreCase);
    }
}
