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
/// 聚合查询参数类
/// </summary>
public class AggregateQueryParameters : TableQueryParameters {
    /// <summary>
    /// 获取或设置聚合函数
    /// </summary>
    /// <remarks>
    /// <para>SUM(): 计算数值列的总和</para>
    /// <para>AVG(): 计算数值列的平均值</para>
    /// <para>MAX(): 找出数值列的最大值</para>
    /// <para>MIN(): 找出数值列的最小值</para>
    /// <para>COUNT(): 计算行数或非空值数</para>
    /// </remarks>
    public required string AggregateExpression { get; set; }

    /// <summary>
    /// 获取或设置 GROUP BY 子句的列名
    /// </summary>
    /// <remarks>
    /// <para>指定分组依据的列，支持多个列用逗号分隔（如"Column1, Column2"）</para>
    /// <para>所有在 AggregateExpression 中出现的非聚合字段（Column1、Column2）必须包含在此属性中，以符合 SQL GROUP BY 规则</para>
    /// <para>注意事项：</para>
    /// <list type="bullet">
    /// <item><description>列名需与数据库表定义一致</description></item>
    /// <item><description>如果为空，则不应用 GROUP BY，仅执行简单聚合（如"COUNT(*)"）</description></item>
    /// </list>
    /// </remarks>
    public string? GroupBy { get; set; }

    /// <summary>
    /// 获取或设置 HAVING 子句的条件表达式
    /// </summary>
    /// <remarks>
    /// <para>定义聚合后的过滤条件，应用于GROUP BY后的结果，例如"COUNT(*) > 10"筛选点击次数大于10的操作</para>
    /// <para>支持标准SQL运算符（&gt;, &lt;, =, &gt;=, &lt;=, &lt;&gt;, LIKE）和逻辑运算（AND, OR）</para>
    /// </remarks>
    public string? Having { get; set; }
}
