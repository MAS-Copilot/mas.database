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

internal class SqlGeneratorFactory : ISqlGeneratorFactory {
    public ISqlGenerator Create(DatabaseType type) {
        return type switch {
            DatabaseType.MySql => new MySqlSqlGenerator(),
            _ => throw new NotSupportedException($"暂不支持数据库类型：{type}")
        };
    }

    public ISqlGenerator Create(IDbConfig config) {
        return Create(config.Type);
    }
}
