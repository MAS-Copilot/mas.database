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
/// 自定义属性类，用于将类的属性映射到数据库表的列
/// </summary>
/// <remarks>
/// 使用此属性可以详细定义列的各项参数，如数据类型、是否主键等
/// </remarks>
/// <param name="name">列的名称</param>
/// <param name="dataType">列的数据类型</param>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public class ColumnAttribute(string name, string dataType) : Attribute {
    /// <summary>
    /// 获取列的名称
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// 获取列的类型
    /// </summary>
    public string DataType { get; } = dataType;

    /// <summary>
    /// 获取或设置列是否为主键
    /// </summary>
    public bool IsPrimaryKey { get; set; } = false;

    /// <summary>
    /// 获取或设置列是否自动递增
    /// </summary>
    public bool IsAutoIncrement { get; set; } = false;

    /// <summary>
    /// 获取或设置列是否可为空
    /// </summary>
    public bool IsNullable { get; set; } = true;

    /// <summary>
    /// 获取或设置列的默认值
    /// </summary>
    public string? Default { get; set; } = null;

    /// <summary>
    /// 获取或设置列是否唯一
    /// </summary>
    public bool IsUnique { get; set; } = false;

    /// <summary>
    /// 获取或设置列的备注信息
    /// </summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置外键表的名称
    /// </summary>
    public string ForeignKeyTable { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置外键列的名称
    /// </summary>
    public string ForeignKeyColumn { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置列的长度（适用于需要长度的类型，如 VARCHAR）
    /// </summary>
    public int Length { get; set; } = 255;

    /// <summary>
    /// 获取或设置在更新操作中是否为可更新的字段
    /// </summary>
    /// <remarks>即不小心包含该字段，也会被排除</remarks>
    public bool IsUpdatable { get; set; } = true;
}
