// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

namespace MAS.Database.DataAccess;

/// <summary>
/// 从源类型映射到目标类型，并支持反向映射的通用映射器接口
/// </summary>
/// <typeparam name="TSource">源数据类型</typeparam>
/// <typeparam name="TDestination">目标数据类型</typeparam>
public interface IDataMapper<TSource, TDestination> {
    /// <summary>
    /// 将源类型的数据映射到目标类型
    /// </summary>
    /// <param name="source">源数据对象</param>
    /// <returns>映射后的目标类型对象</returns>
    TDestination Map(TSource source);

    /// <summary>
    /// 将目标类型的数据映射回源类型
    /// </summary>
    /// <param name="destination">目标数据对象</param>
    /// <returns>映射后的源类型对象</returns>
    TSource MapBack(TDestination? destination);
}
