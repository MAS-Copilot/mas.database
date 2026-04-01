// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Data;

namespace MAS.Database.DataAccess;

internal class DefaultEntityMapper<T> : IEntityMapper<T> where T : new() {
    public T Map(IDataReader reader) {
        return DaHelper.MapEntityFromReader<T>(reader);
    }
}
