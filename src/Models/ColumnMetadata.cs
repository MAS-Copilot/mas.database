// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Reflection;

namespace MAS.Database;

internal sealed class ColumnMetadata {
    public required PropertyInfo Property { get; init; }
    public required ColumnAttribute Column { get; init; }
}
