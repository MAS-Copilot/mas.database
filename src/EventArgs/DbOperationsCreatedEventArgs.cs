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
/// 数据库操作实例创建事件参数
/// </summary>
public class DbOperationsCreatedEventArgs(IDbOperations protocol) : EventArgs {
    /// <summary>
    /// 获取该数据库标识
    /// </summary>
    public string InstanceId => Config.GetInstanceKey();

    /// <summary>
    /// 获取该数据库的配置
    /// </summary>
    public IDbConfig Config => Protocol.Configuration;

    /// <summary>
    /// 获取该数据库操作实例
    /// </summary>
    public IDbOperations Protocol { get; } = protocol;
}
