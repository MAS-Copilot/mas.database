// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

namespace MAS.Database.DataAccess;

/// <summary>
/// 表数据查询参数
/// </summary>
public class TableQueryParameters : ICloneable {
    /// <summary>
    /// 获取或设置表名
    /// </summary>
    public string TableName { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置每页记录数
    /// </summary>
    public int PageSize { get; set; } = 100;

    /// <summary>
    /// 获取或设置页码（从 1 开始）
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// 获取或设置开始日期
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 获取或设置结束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 获取或设置搜索文本
    /// </summary>
    public string? SearchText { get; set; }

    /// <summary>
    /// 获取或设置用于模糊搜索的列名集合
    /// </summary>
    /// <remarks>仅当 <see cref="SearchMode"/> 为 <see cref="SearchModeType.Fuzzy"/> 时生效</remarks>
    public List<string> SearchColumns { get; set; } = [];

    /// <summary>
    /// 获取或设置搜索模式
    /// </summary>
    public SearchModeType SearchMode { get; set; } = SearchModeType.Condition;

    /// <summary>
    /// 获取或设置用于日期过滤的列名。如果为空，则不应用日期过滤
    /// </summary>
    public string? DateColumn { get; set; }

    /// <summary>
    /// 获取或设置排序的列名。默认使用主键 "Id"
    /// </summary>
    public string? SortColumn { get; set; }

    /// <summary>
    /// 获取或设置是否降序排序。默认为升序
    /// </summary>
    public bool SortDescending { get; set; } = false;

    /// <inheritdoc/>
    public object Clone() {
        return new TableQueryParameters {
            TableName = TableName,
            PageSize = PageSize,
            PageNumber = PageNumber,
            StartDate = StartDate,
            EndDate = EndDate,
            DateColumn = DateColumn,
            SortColumn = SortColumn,
            SortDescending = SortDescending,
            SearchText = SearchText,
            SearchMode = SearchMode,
            SearchColumns = [.. SearchColumns]
        };
    }
}
