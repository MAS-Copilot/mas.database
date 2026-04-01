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

internal class DbInitializerFactory : IDbInitializerFactory {
    public IDbInitializer Create(IDbConfig config) {
        return config.Type switch {
            DatabaseType.MySql => new MySqlDbInitializer(config),
            _ => throw new NotSupportedException($"不支持的数据库类型：{config.Type}")
        };
    }
}
