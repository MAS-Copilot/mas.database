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
/// 自定义属性类，用于标记实体类上的索引
/// </summary>
/// <remarks>
/// 支持单个索引和联合索引。应用于类级别，可多次使用
/// </remarks>
/// <param name="name">索引名称，必须唯一</param>
/// <param name="columns">索引涉及的列名数组，支持联合索引</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public class IndexAttribute(string name, params string[] columns) : Attribute {
    /// <summary>
    /// 获取索引名称
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// 获取索引列列表
    /// </summary>
    public string[] Columns { get; } = columns;

    /// <summary>
    /// 获取或设置是否为唯一索引
    /// </summary>
    public bool IsUnique { get; set; } = false;

    /// <summary>
    /// 获取或设置索引注释
    /// </summary>
    public string Comment { get; set; } = string.Empty;
}
