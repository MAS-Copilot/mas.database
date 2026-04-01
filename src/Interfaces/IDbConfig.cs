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
/// 数据库的基本参数配置接口
/// </summary>
public interface IDbConfig : ICloneable {
    /// <summary>
    /// 获取或设置数据库类型
    /// </summary>
    DatabaseType Type { get; set; }

    /// <summary>
    /// 获取或设置数据库服务器地址
    /// </summary>
    string Server { get; set; }

    /// <summary>
    /// 获取或设置数据库服务器端口
    /// </summary>
    ushort Port { get; set; }

    /// <summary>
    /// 获取或设置数据库名称
    /// </summary>
    string DatabaseName { get; set; }

    /// <summary>
    /// 获取或设置数据库用户名
    /// </summary>
    string User { get; set; }

    /// <summary>
    /// 获取或设置数据库密码
    /// </summary>
    string Password { get; set; }

    /// <summary>
    /// 获取或设置连接数据库的超时时间（秒）
    /// </summary>
    ushort ConnectionTimeout { get; set; }

    /// <summary>
    /// 获取数据库连接字符串
    /// </summary>
    /// <exception cref="NotSupportedException">数据库类型不受支持时</exception>
    string GetConnectionString();

    /// <summary>
    /// 获取服务器级连接字符串（不包含数据库名称，用于创建数据库等操作）
    /// </summary>
    /// <exception cref="NotSupportedException">数据库类型不受支持时</exception>
    string GetServerConnectionString();

    /// <summary>
    /// 泛型克隆方法，返回指定类型的克隆实例
    /// </summary>
    /// <typeparam name="T">克隆实例的类型，必须实现 <see cref="IDbConfig"/> 接口</typeparam>
    /// <returns>克隆后的实例</returns>
    T Clone<T>() where T : IDbConfig, new();
}
