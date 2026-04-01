// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using MAS.Database.DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace MAS.Database;

/// <summary>
/// 提供扩展方法，用于在 <see cref="IServiceCollection"/> 中注册与数据库相关的服务
/// </summary>
public static class ServiceCollectionExtensions {
    /// <summary>
    /// 在指定的 <see cref="IServiceCollection"/> 中注册所有数据库相关的服务
    /// </summary>
    /// <remarks>
    /// <list>
    /// <item><description><see cref="IDbOperationsProvider"/>：数据库操作实例提供者</description></item>
    /// <item><description><see cref="IDbInitializerFactory"/>：数据库初始化器工厂</description></item>
    /// <item><description><see cref="ISqlGeneratorFactory"/>：实体 SQL 生成器工厂</description></item>
    /// <item><description><see cref="IDbOperationsFactory"/>：数据库操作实例工厂</description></item>
    /// </list>
    /// </remarks>
    /// <param name="services">要添加服务的 <see cref="IServiceCollection"/> 实例</param>
    /// <returns>已注册的服务集合</returns>
    public static IServiceCollection AddDatabase(this IServiceCollection services) {
        _ = services.AddSingleton<IDbOperationsProvider, DbOperationsProvider>();
        _ = services.AddSingleton<IDbInitializerFactory, DbInitializerFactory>();
        _ = services.AddSingleton<ISqlGeneratorFactory, SqlGeneratorFactory>();
        _ = services.AddSingleton<IDbOperationsFactory, DbOperationsFactory>();

        return services;
    }

    /// <summary>
    /// 在指定的 <see cref="IServiceCollection"/> 中注册通用仓储
    /// </summary>
    /// <remarks>
    /// <list>
    /// <item><description><see cref="IRepository{TEntity}"/>：通用泛型仓储</description></item>
    /// </list>
    /// </remarks>
    /// <param name="services">要添加服务的 <see cref="IServiceCollection"/> 实例</param>
    /// <returns>已注册的服务集合</returns>
    public static IServiceCollection AddRepositories(this IServiceCollection services) {
        _ = services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        return services;
    }
}
