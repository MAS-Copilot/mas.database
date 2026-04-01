// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using MAS.Database.MySql;

namespace MAS.Database;

internal sealed class DbOperationsFactory : IDbOperationsFactory {
    public IDbOperations Create(IDbConfig config) {
        return config.Type switch {
            DatabaseType.MySql => new MySqlOperations(config),
            _ => throw new NotSupportedException($"不支持的数据库配置类型：{config.GetType().FullName}")
        };
    }

    public TDbOperations Create<TDbOperations>(IDbConfig config) where TDbOperations : class, IDbOperations {
        IDbOperations dbOperations = Create(config);

        if (dbOperations is not TDbOperations typedDbOperations) {
            throw new InvalidCastException(
                $"数据库操作实例类型不匹配，实际类型为 {dbOperations.GetType().FullName}，目标类型为 {typeof(TDbOperations).FullName}");
        }

        return typedDbOperations;
    }
}
