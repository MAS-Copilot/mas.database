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
/// SQL 生成器工厂接口
/// </summary>
public interface ISqlGeneratorFactory {
    /// <summary>
    /// 根据数据库类型创建 SQL 生成器实例
    /// </summary>
    /// <param name="type">数据库类型</param>
    /// <returns>对应数据库类型的 SQL 生成器实例</returns>
    /// <exception cref="NotSupportedException">不支持的数据库类型时抛出</exception>
    ISqlGenerator Create(DatabaseType type);

    /// <summary>
    /// 根据数据库配置创建 SQL 生成器实例
    /// </summary>
    /// <param name="config">数据库配置实例</param>
    /// <returns>对应数据库类型的 SQL 生成器实例</returns>
    /// <exception cref="NotSupportedException">不支持的数据库类型时抛出</exception>
    ISqlGenerator Create(IDbConfig config);
}
