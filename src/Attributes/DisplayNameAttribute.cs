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
/// 自定义属性类，用于标记实体属性上的显示名称
/// </summary>
/// <remarks>
/// 应用于属性级别，用于 DataGrid 等 UI 组件的列标题显示
/// </remarks>
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public class DisplayNameAttribute : Attribute {
    /// <summary>
    /// 构造函数，初始化 <see cref="DisplayNameAttribute"/> 新实例
    /// </summary>
    /// <param name="isVisible">是否显示</param>
    public DisplayNameAttribute(bool isVisible) {
        IsVisible = isVisible;
    }

    /// <summary>
    /// 构造函数，初始化 <see cref="DisplayNameAttribute"/> 新实例
    /// </summary>
    /// <param name="displayName">显示名称</param>
    public DisplayNameAttribute(string displayName) {
        DisplayName = displayName;
    }

    /// <summary>
    /// 获取显示名称
    /// </summary>
    /// <remarks>如果为空，默认以属性名</remarks>
    public string? DisplayName { get; }

    /// <summary>
    /// 获取或设置列的工具提示文本
    /// </summary>
    public string? ToolTip { get; set; }

    /// <summary>
    /// 获取或设置是否在 UI 中显示该列，默认 true
    /// </summary>
    /// <remarks>
    /// 如果为 false，则在 DataGrid 等组件中隐藏该列，例如用于敏感数据如密码
    /// </remarks>
    public bool IsVisible { get; set; } = true;
}
