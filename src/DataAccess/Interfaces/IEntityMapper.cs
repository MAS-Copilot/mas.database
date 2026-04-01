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
/// 将 IDataReader 的数据映射到一个特定类型的实体对象上
/// </summary>
/// <typeparam name="T">映射目标的实体类型</typeparam>
public interface IEntityMapper<T> {
    /// <summary>
    /// 将IDataReader中的数据映射到特定类型的实体对象
    /// </summary>
    /// <param name="reader">包含从数据库读取的数据的IDataReader</param>
    /// <returns>映射后的实体对象</returns>
    T Map(IDataReader reader);
}
