// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Globalization;
using System.Reflection;

namespace MAS.Database;

internal static class SqlGeneratorMetadataHelper {
    private static readonly HashSet<string> ExcludedProperties = ["IsModified", "ObjectId"];

    public static string GetTableName(Type entityType) {
        ArgumentNullException.ThrowIfNull(entityType);

        return entityType.GetCustomAttribute<TableAttribute>()?.Name
            ?? throw new InvalidOperationException($"实体类 {entityType.Name} 未标注 TableAttribute。");
    }

    public static TableAttribute GetTableAttribute(Type entityType) {
        ArgumentNullException.ThrowIfNull(entityType);

        return entityType.GetCustomAttribute<TableAttribute>()
            ?? throw new InvalidOperationException($"实体类 {entityType.Name} 未标注 TableAttribute。");
    }

    public static IReadOnlyList<ColumnMetadata> GetColumnMetadataList(Type entityType) {
        ArgumentNullException.ThrowIfNull(entityType);

        List<ColumnMetadata> columns = [];

        foreach (PropertyInfo property in entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)) {
            if (!property.CanRead || !property.CanWrite || ExcludedProperties.Contains(property.Name)) {
                continue;
            }

            ColumnAttribute? columnAttribute = property.GetCustomAttribute<ColumnAttribute>();
            if (columnAttribute == null) {
                continue;
            }

            columns.Add(new ColumnMetadata {
                Property = property,
                Column = columnAttribute
            });
        }

        if (columns.Count == 0) {
            throw new InvalidOperationException($"实体类 {entityType.Name} 没有任何标注 ColumnAttribute 的属性。");
        }

        return columns;
    }

    public static ColumnMetadata ResolveColumnMetadata(Type entityType, string fieldName) {
        ArgumentNullException.ThrowIfNull(entityType);
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);

        IReadOnlyList<ColumnMetadata> columns = GetColumnMetadataList(entityType);

        ColumnMetadata? metadata = columns.FirstOrDefault(x =>
            string.Equals(x.Property.Name, fieldName, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(x.Column.Name, fieldName, StringComparison.OrdinalIgnoreCase));

        return metadata ?? throw new InvalidOperationException(
            $"实体类 {entityType.Name} 中未找到字段 {fieldName} 对应的属性或列。");
    }

    public static string ResolveColumnName(Type entityType, string fieldName) {
        return ResolveColumnMetadata(entityType, fieldName).Column.Name;
    }

    public static string ResolveParameterName(Type entityType, string fieldName) {
        return ResolveColumnMetadata(entityType, fieldName).Property.Name;
    }

    public static IReadOnlyList<ColumnMetadata> GetInsertableColumns(Type entityType) {
        return [.. GetColumnMetadataList(entityType).Where(x => !x.Column.IsAutoIncrement)];
    }

    public static IReadOnlyList<ColumnMetadata> GetUpdatableColumns(Type entityType, params string[] conditionFields) {
        HashSet<string> conditionPropertyNames = conditionFields?
            .Select(field => ResolveColumnMetadata(entityType, field).Property.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase)
            ?? [];

        return [.. GetColumnMetadataList(entityType)
            .Where(x => !x.Column.IsPrimaryKey)
            .Where(x => x.Column.IsUpdatable)
            .Where(x => !conditionPropertyNames.Contains(x.Property.Name))];
    }

    public static IReadOnlyList<ColumnMetadata> GetPrimaryKeyColumns(Type entityType) {
        return [.. GetColumnMetadataList(entityType).Where(x => x.Column.IsPrimaryKey)];
    }

    public static IReadOnlyList<ColumnMetadata> GetUniqueColumns(Type entityType) {
        return [.. GetColumnMetadataList(entityType).Where(x => x.Column.IsUnique)];
    }

    public static IReadOnlyList<IndexAttribute> GetIndexes(Type entityType) {
        ArgumentNullException.ThrowIfNull(entityType);

        return [.. entityType.GetCustomAttributes<IndexAttribute>()];
    }

    public static string BuildWhereClause(Type entityType, params string[] conditionFields) {
        if (conditionFields == null || conditionFields.Length == 0) {
            throw new ArgumentException("必须至少提供一个条件字段", nameof(conditionFields));
        }

        List<string> conditions = [];

        foreach (string field in conditionFields) {
            ColumnMetadata metadata = ResolveColumnMetadata(entityType, field);
            conditions.Add($"`{metadata.Column.Name}` = @{metadata.Property.Name}");
        }

        return string.Join(" AND ", conditions);
    }

    public static bool ShouldIncludeInUpdate(object? entity, ColumnMetadata metadata) {
        object? value = metadata.Property.GetValue(entity);

        if (value == null) {
            return false;
        }

        SkipUpdateIfValueAttribute? skipAttribute = metadata.Property.GetCustomAttribute<SkipUpdateIfValueAttribute>();
        if (skipAttribute == null) {
            return true;
        }

        object? skipValue = ConvertStringToPropertyType(skipAttribute.ValueToSkip, metadata.Property.PropertyType);
        return !Equals(value, skipValue);
    }

    public static string EscapeSqlString(string? value) {
        return (value ?? string.Empty).Replace("'", "''");
    }

    public static object? ConvertStringToPropertyType(string? value, Type targetType) {
        if (value == null) {
            return null;
        }

        Type actualType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (actualType == typeof(string)) {
            return value;
        }

        if (actualType.IsEnum) {
            return Enum.Parse(actualType, value, true);
        }

        if (actualType == typeof(Guid)) {
            return Guid.Parse(value);
        }

        if (actualType == typeof(bool)) {
            if (string.Equals(value, "1", StringComparison.OrdinalIgnoreCase)) {
                return true;
            }

            if (string.Equals(value, "0", StringComparison.OrdinalIgnoreCase)) {
                return false;
            }

            return bool.Parse(value);
        }

        if (actualType == typeof(DateTime)) {
            return DateTime.Parse(value, CultureInfo.InvariantCulture);
        }

        return Convert.ChangeType(value, actualType, CultureInfo.InvariantCulture);
    }
}
