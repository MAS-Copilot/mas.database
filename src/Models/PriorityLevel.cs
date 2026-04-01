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
/// 定义表的创建优先级等级（逻辑顺序，数值越小优先级越高）
/// </summary>
public enum PriorityLevel {
    /// <summary>
    /// 最高优先级，无依赖，最先创建
    /// </summary>
    LevelA = 0,

    /// <summary>
    /// 高优先级，仅次于 LevelA 之后创建
    /// </summary>
    LevelB = 1,

    /// <summary>
    /// 中间优先级，依赖 LevelB 或更高等级的表
    /// </summary>
    LevelC = 2,

    /// <summary>
    /// 低优先级，依赖 LevelC 或更高等级的表
    /// </summary>
    LevelD = 3,

    /// <summary>
    /// 最低优先级，依赖 LevelD 或更高等级的表
    /// </summary>
    LevelE = 4,
}
