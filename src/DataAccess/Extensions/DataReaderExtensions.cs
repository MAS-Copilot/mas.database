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

namespace MAS.Database.DataAccess;

/// <summary>
/// IDataReader 扩展方法
/// </summary>
public static class DataReaderExtensions {
    /// <summary>
    /// 检查 IDataReader 中是否包含指定的列
    /// </summary>
    /// <param name="reader">数据读取器</param>
    /// <param name="columnName">列名</param>
    /// <returns>如果存在返回 true，否则返回 false</returns>
    public static bool HasColumn(this IDataReader reader, string columnName) {
        for (int i = 0; i < reader.FieldCount; i++) {
            if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase)) {
                return true;
            }
        }

        return false;
    }
}

