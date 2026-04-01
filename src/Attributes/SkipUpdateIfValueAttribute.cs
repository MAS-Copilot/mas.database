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
/// 标记在更新操作中，如果字符串字段值为指定值，则跳过更新该字段
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public class SkipUpdateIfValueAttribute(string valueToSkip) : Attribute {
    /// <summary>
    /// 获取要跳过更新的字符串值
    /// </summary>
    public string ValueToSkip { get; } = valueToSkip;
}
