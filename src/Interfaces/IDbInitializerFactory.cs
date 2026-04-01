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
/// 数据库初始化器工厂接口
/// </summary>
public interface IDbInitializerFactory {
    /// <summary>
    /// 根据数据库配置创建初始化器实例
    /// </summary>
    /// <param name="config">数据库配置</param>
    /// <returns>对应数据库类型的初始化器实例</returns>
    /// <exception cref="NotSupportedException">不支持的数据库类型时抛出</exception>
    IDbInitializer Create(IDbConfig config);
}
