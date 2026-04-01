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
using System.Reflection;

namespace MAS.Database.DataAccess;

/// <summary>
/// 仓储帮助类
/// </summary>
public static class DaHelper {
    /// <summary>
    /// 从实体对象生成参数字典
    /// </summary>
    /// <remarks>实体的属性名称需要完全与数据库参数名称一致</remarks>
    /// <typeparam name="T">实体类型</typeparam>
    /// <param name="entity">实体对象</param>
    /// <returns>参数字典</returns>
    public static IDictionary<string, object> GetParametersFromEntity<T>(T entity) {
        var parameters = new Dictionary<string, object>();

        foreach (var prop in typeof(T).GetProperties()) {
            var value = prop.GetValue(entity) ?? DBNull.Value;
            parameters.Add("@" + prop.Name, value);
        }

        return parameters;
    }

    /// <summary>
    /// 将 <see cref="IDataReader"/> 当前行的数据映射到指定类型的实体对象
    /// </summary>
    /// <typeparam name="T">目标实体的类型</typeparam>
    /// <param name="reader">数据读取器</param>
    /// <returns>映射后的实体对象</returns>
    // TODO: 使用表达式树优化性能
    public static T MapEntityFromReader<T>(IDataReader reader) where T : new() {
        T entity = new();
        foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)) {
            if (!reader.HasColumn(prop.Name) || reader[prop.Name] == DBNull.Value) {
                continue;
            }

            var propertyType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            prop.SetValue(entity, Convert.ChangeType(reader[prop.Name], propertyType));
        }

        return entity;
    }
}
