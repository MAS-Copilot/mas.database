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

namespace MAS.Database.MySql;

internal sealed class MySqlSqlGenerator : ISqlGenerator {
    public string GenerateCreateIndexSql(Type entityType, IndexAttribute indexAttribute) {
        string tableName = SqlGeneratorMetadataHelper.GetTableName(entityType);
        string unique = indexAttribute.IsUnique ? "UNIQUE " : string.Empty;

        string columns = string.Join(", ", indexAttribute.Columns.Select(column =>
            $"`{SqlGeneratorMetadataHelper.ResolveColumnName(entityType, column)}`"));

        return $"CREATE {unique}INDEX `{indexAttribute.Name}` ON `{tableName}` ({columns});";
    }

    public string GenerateCreateTableSql(Type entityType) {
        TableAttribute tableAttribute = SqlGeneratorMetadataHelper.GetTableAttribute(entityType);
        IReadOnlyList<ColumnMetadata> columns = SqlGeneratorMetadataHelper.GetColumnMetadataList(entityType);

        List<string> definitions = [];

        foreach (ColumnMetadata metadata in columns) {
            definitions.Add(BuildColumnDefinition(metadata.Column));
        }

        List<string> primaryKeys = [.. columns
            .Where(x => x.Column.IsPrimaryKey)
            .Select(x => $"`{x.Column.Name}`")];

        if (primaryKeys.Count > 0) {
            definitions.Add($"PRIMARY KEY ({string.Join(", ", primaryKeys)})");
        }

        foreach (ColumnMetadata metadata in columns.Where(x =>
                     !string.IsNullOrWhiteSpace(x.Column.ForeignKeyTable) &&
                     !string.IsNullOrWhiteSpace(x.Column.ForeignKeyColumn))) {
            definitions.Add(
                $"FOREIGN KEY (`{metadata.Column.Name}`) REFERENCES `{metadata.Column.ForeignKeyTable}`(`{metadata.Column.ForeignKeyColumn}`)");
        }

        string tableComment = SqlGeneratorMetadataHelper.EscapeSqlString(
            tableAttribute.Comment ??
            tableAttribute.DisplayName ??
            tableAttribute.Name);

        return $"""
CREATE TABLE IF NOT EXISTS `{tableAttribute.Name}` (
    {string.Join(",\n    ", definitions)}
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='{tableComment}';
""";
    }

    public string GenerateDeleteSql<TEntity>(params string[] conditionFields) {
        Type entityType = typeof(TEntity);
        string tableName = SqlGeneratorMetadataHelper.GetTableName(entityType);
        string whereClause = SqlGeneratorMetadataHelper.BuildWhereClause(entityType, conditionFields);

        return $"DELETE FROM `{tableName}` WHERE {whereClause};";
    }

    public string GenerateInsertSql<TEntity>() {
        Type entityType = typeof(TEntity);
        string tableName = SqlGeneratorMetadataHelper.GetTableName(entityType);
        IReadOnlyList<ColumnMetadata> columns = SqlGeneratorMetadataHelper.GetInsertableColumns(entityType);

        string insertColumns = string.Join(", ", columns.Select(x => $"`{x.Column.Name}`"));
        string insertParameters = string.Join(", ", columns.Select(x => $"@{x.Property.Name}"));

        return $"""
INSERT INTO `{tableName}` ({insertColumns})
VALUES ({insertParameters});
""";
    }

    public string GenerateSelectAllSql<TEntity>() {
        string tableName = SqlGeneratorMetadataHelper.GetTableName(typeof(TEntity));
        return $"SELECT * FROM `{tableName}`;";
    }

    public string GenerateSelectByFieldSql<TEntity>(string fieldName) {
        Type entityType = typeof(TEntity);
        string tableName = SqlGeneratorMetadataHelper.GetTableName(entityType);
        ColumnMetadata metadata = SqlGeneratorMetadataHelper.ResolveColumnMetadata(entityType, fieldName);

        return $"SELECT * FROM `{tableName}` WHERE `{metadata.Column.Name}` = @{metadata.Property.Name};";
    }

    public string GenerateUpdateSql<TEntity>(TEntity entity, params string[] conditionFields) {
        Type entityType = typeof(TEntity);
        string tableName = SqlGeneratorMetadataHelper.GetTableName(entityType);
        IReadOnlyList<ColumnMetadata> updateColumns =
            SqlGeneratorMetadataHelper.GetUpdatableColumns(entityType, conditionFields);

        List<string> assignments = [];

        foreach (ColumnMetadata metadata in updateColumns) {
            if (!SqlGeneratorMetadataHelper.ShouldIncludeInUpdate(entity, metadata)) {
                continue;
            }

            assignments.Add($"`{metadata.Column.Name}` = @{metadata.Property.Name}");
        }

        if (assignments.Count == 0) {
            throw new InvalidOperationException($"实体类 {entityType.Name} 没有可更新的字段。");
        }

        string whereClause = SqlGeneratorMetadataHelper.BuildWhereClause(entityType, conditionFields);

        return $"""
UPDATE `{tableName}`
SET {string.Join(", ", assignments)}
WHERE {whereClause};
""";
    }

    public string GenerateUpsertSql<TEntity>() {
        Type entityType = typeof(TEntity);
        string tableName = SqlGeneratorMetadataHelper.GetTableName(entityType);

        IReadOnlyList<ColumnMetadata> insertColumns =
            SqlGeneratorMetadataHelper.GetInsertableColumns(entityType);

        IReadOnlyList<ColumnMetadata> updateColumns =
            [.. SqlGeneratorMetadataHelper.GetColumnMetadataList(entityType)
                .Where(x => !x.Column.IsPrimaryKey)
                .Where(x => x.Column.IsUpdatable)];

        if (insertColumns.Count == 0) {
            throw new InvalidOperationException($"实体类 {entityType.Name} 没有可插入的字段。");
        }

        if (updateColumns.Count == 0) {
            throw new InvalidOperationException($"实体类 {entityType.Name} 没有可更新的字段，无法生成 UPSERT SQL。");
        }

        string insertColumnSql = string.Join(", ", insertColumns.Select(x => $"`{x.Column.Name}`"));
        string insertParameterSql = string.Join(", ", insertColumns.Select(x => $"@{x.Property.Name}"));

        List<string> assignments = [];

        foreach (ColumnMetadata metadata in updateColumns) {
            SkipUpdateIfValueAttribute? skipAttribute =
                metadata.Property.GetCustomAttributes(typeof(SkipUpdateIfValueAttribute), false)
                    .Cast<SkipUpdateIfValueAttribute>()
                    .FirstOrDefault();

            if (skipAttribute != null) {
                string skipLiteral = BuildSqlLiteral(skipAttribute.ValueToSkip, metadata.Property.PropertyType);
                assignments.Add(
                    $"`{metadata.Column.Name}` = IF(@{metadata.Property.Name} <> {skipLiteral}, @{metadata.Property.Name}, `{metadata.Column.Name}`)");
                continue;
            }

            if (IsNullableType(metadata.Property.PropertyType) || metadata.Property.PropertyType == typeof(string)) {
                assignments.Add(
                    $"`{metadata.Column.Name}` = IF(@{metadata.Property.Name} IS NOT NULL, @{metadata.Property.Name}, `{metadata.Column.Name}`)");
                continue;
            }

            assignments.Add($"`{metadata.Column.Name}` = @{metadata.Property.Name}");
        }

        return $"""
INSERT INTO `{tableName}` ({insertColumnSql})
VALUES ({insertParameterSql})
ON DUPLICATE KEY UPDATE
    {string.Join(",\n    ", assignments)};
""";
    }

    #region Private Methods

    private static string BuildColumnDefinition(ColumnAttribute column) {
        List<string> parts = [$"`{column.Name}`", column.DataType];

        parts.Add(column.IsNullable ? "NULL" : "NOT NULL");

        if (column.IsAutoIncrement) {
            parts.Add("AUTO_INCREMENT");
        }

        if (column.IsUnique && !column.IsPrimaryKey) {
            parts.Add("UNIQUE");
        }

        if (!string.IsNullOrWhiteSpace(column.Default)) {
            parts.Add($"DEFAULT {column.Default}");
        }

        if (!string.IsNullOrWhiteSpace(column.Comment)) {
            parts.Add($"COMMENT '{SqlGeneratorMetadataHelper.EscapeSqlString(column.Comment)}'");
        }

        return string.Join(" ", parts);
    }

    private static bool IsNullableType(Type type) {
        return !type.IsValueType || Nullable.GetUnderlyingType(type) != null;
    }

    private static string BuildSqlLiteral(string value, Type propertyType) {
        Type actualType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        if (actualType == typeof(string) || actualType == typeof(char) || actualType == typeof(Guid)) {
            return $"'{SqlGeneratorMetadataHelper.EscapeSqlString(value)}'";
        }

        if (actualType == typeof(bool)) {
            bool hasBoolValue = value == "1" || bool.Parse(value);
            return hasBoolValue ? "1" : "0";
        }

        if (actualType.IsEnum) {
            object enumValue = Enum.Parse(actualType, value, true);
            return Convert.ToInt64(enumValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
        }

        if (actualType == typeof(DateTime)) {
            DateTime dateTime = DateTime.Parse(value, CultureInfo.InvariantCulture);
            return $"'{dateTime:yyyy-MM-dd HH:mm:ss}'";
        }

        return Convert.ToString(
                   Convert.ChangeType(value, actualType, CultureInfo.InvariantCulture),
                   CultureInfo.InvariantCulture)
               ?? "NULL";
    }

    #endregion
}
