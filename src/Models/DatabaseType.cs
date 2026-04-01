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
/// 数据库类型枚举
/// </summary>
public enum DatabaseType {
    /// <summary>
    /// SqlServer数据库：由微软开发，是一个关系型数据库管理系统。
    /// 广泛用于企业环境中，特别是与.NET技术栈集成的场景。
    /// 支持高级的数据分析、复杂的事务处理以及企业级的数据管理需求
    /// </summary>
    SqlServer,

    /// <summary>
    /// MySql数据库：是一个开源的关系型数据库管理系统，由Oracle公司维护。
    /// 由于其性能高、成本低、可扩展性好，特别适合中小型网站。
    /// 它支持多种编程语言的接口，包括 PHP、Python、Java 等
    /// </summary>
    MySql,

    /// <summary>
    /// PostgreSQL数据库：一个强大的开源对象关系型数据库系统，以其高度的标准兼容性和扩展性而闻名。
    /// 它支持大型的数据体系和复杂的查询操作，是金融、科研等数据密集型行业的优选
    /// </summary>
    PostgreSql,

    /// <summary>
    /// Oracle数据库：由Oracle公司开发，是世界上应用最广泛的商业关系型数据库管理系统之一。
    /// 它支持跨平台部署和大规模并行处理，适用于需要极高数据一致性和可用性的商业环境
    /// </summary>
    Oracle,

    /// <summary>
    /// SQLite数据库：一个轻量级的嵌入式数据库，它存储整个数据库作为一个单独的跨平台的磁盘文件。
    /// 适合于需要简单数据库系统的应用，例如移动应用、小型桌面应用等
    /// </summary>
    SQLite
}
