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
/// 自定义属性类，用于将类映射到数据库表
/// </summary>
/// <remarks>
/// 建议表名遵循数据库命名规范
/// <para>
/// 除了 PostgreSQL 数据库可以使用帕斯卡命名，其它建议蛇形命名
/// </para>
/// </remarks>
/// <param name="name">表的名称</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class TableAttribute(string name) : Attribute {
    /// <summary>
    /// 获取数据库中表的名称
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// 获取或设置表的显示名称
    /// </summary>
    /// <remarks>如果为空，默认使用 Name</remarks>
    public string? DisplayName { get; set; }

    /// <summary>
    /// 获取或设置表的描述信息
    /// </summary>
    /// <remarks>如果为空，默认使用 Name</remarks>
    public string? Comment { get; set; }
}
