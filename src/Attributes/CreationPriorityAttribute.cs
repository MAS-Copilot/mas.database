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
/// 表创建优先级特性，用于在构建数据库表结构时为类型指定初始创建的优先顺序
/// </summary>
/// <param name="level">指定的优先级枚举值</param>
// TODO: 替换为自动的拓扑排序
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class CreationPriorityAttribute(PriorityLevel level) : Attribute {
    /// <summary>
    /// 获取优先级级别
    /// </summary>
    public PriorityLevel Level { get; } = level;
}
