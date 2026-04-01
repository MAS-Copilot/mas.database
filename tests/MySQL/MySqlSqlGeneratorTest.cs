// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using MAS.Database;
using MAS.Database.MySql;

namespace MAS.DatabaseUnitTest.MySQL;

[TestClass]
public sealed class MySqlSqlGeneratorTest {
    private readonly MySqlSqlGenerator sqlGenerator = new();

    public TestContext TestContext { get; set; }

    [TestMethod]
    public void GenerateCreateTableSql_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateCreateTableSql(typeof(TestEntity));

        string expected = """
CREATE TABLE IF NOT EXISTS `test_table` (
    `Id` INT NOT NULL AUTO_INCREMENT COMMENT '主键',
    `Code` VARCHAR(50) NOT NULL UNIQUE COMMENT '编码',
    `Name` VARCHAR(100) NULL COMMENT '名称',
    `Status` INT NOT NULL DEFAULT 0 COMMENT '状态',
    `CreatedAt` DATETIME NOT NULL COMMENT '创建时间',
    `ParentId` INT NULL COMMENT '父级Id',
    PRIMARY KEY (`Id`),
    FOREIGN KEY (`ParentId`) REFERENCES `parent_table`(`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='测试表';
""";

        AssertSqlAreEqual(expected, sql, "生成建表 SQL：包含主键、唯一键、默认值、外键、表注释");
    }

    [TestMethod]
    public void GenerateCreateIndexSql_ShouldReturnExpectedSql() {
        IndexAttribute index = new("IX_Test_Code_Name", "Code", "Name") {
            IsUnique = true,
            Comment = "编码名称联合唯一索引"
        };

        string sql = sqlGenerator.GenerateCreateIndexSql(typeof(TestEntity), index);

        const string expected = "CREATE UNIQUE INDEX `IX_Test_Code_Name` ON `test_table` (`Code`, `Name`);";

        AssertSqlAreEqual(expected, sql, "生成索引 SQL：联合唯一索引");
    }

    [TestMethod]
    public void GenerateInsertSql_ShouldExcludeAutoIncrementColumn() {
        string sql = sqlGenerator.GenerateInsertSql<TestEntity>();

        string expected = """
INSERT INTO `test_table` (`Code`, `Name`, `Status`, `CreatedAt`, `ParentId`)
VALUES (@Code, @Name, @Status, @CreatedAt, @ParentId);
""";

        AssertSqlAreEqual(expected, sql, "生成 Insert SQL：排除自增主键");
    }

    [TestMethod]
    public void GenerateSelectAllSql_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateSelectAllSql<TestEntity>();

        const string expected = "SELECT * FROM `test_table`;";

        AssertSqlAreEqual(expected, sql, "生成 SelectAll SQL：查询整表");
    }

    [TestMethod]
    public void GenerateSelectByFieldSql_ByPropertyName_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateSelectByFieldSql<TestEntity>(nameof(TestEntity.Code));

        const string expected = "SELECT * FROM `test_table` WHERE `Code` = @Code;";

        AssertSqlAreEqual(expected, sql, "生成 SelectByField SQL：按属性名查询");
    }

    [TestMethod]
    public void GenerateSelectByFieldSql_ByColumnName_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateSelectByFieldSql<TestEntity>("Code");

        const string expected = "SELECT * FROM `test_table` WHERE `Code` = @Code;";

        AssertSqlAreEqual(expected, sql, "生成 SelectByField SQL：按列名查询");
    }

    [TestMethod]
    public void GenerateDeleteSql_ByPropertyName_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateDeleteSql<TestEntity>(nameof(TestEntity.Code), nameof(TestEntity.Status));

        const string expected = "DELETE FROM `test_table` WHERE `Code` = @Code AND `Status` = @Status;";

        AssertSqlAreEqual(expected, sql, "生成 Delete SQL：按多个属性名作为条件");
    }

    [TestMethod]
    public void GenerateDeleteSql_ByColumnName_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateDeleteSql<TestEntity>("Code", "Status");

        const string expected = "DELETE FROM `test_table` WHERE `Code` = @Code AND `Status` = @Status;";

        AssertSqlAreEqual(expected, sql, "生成 Delete SQL：按多个列名作为条件");
    }

    [TestMethod]
    public void GenerateUpdateSql_ShouldExcludePrimaryKeyConditionFieldAndNonUpdatableField() {
        TestEntity entity = new() {
            Id = 1,
            Code = "A001",
            Name = "新名称",
            Status = 2,
            CreatedAt = new DateTime(2026, 3, 27, 12, 0, 0),
            ParentId = 99
        };

        string sql = sqlGenerator.GenerateUpdateSql(entity, nameof(TestEntity.Id));

        string expected = """
UPDATE `test_table`
SET `Code` = @Code, `Name` = @Name, `CreatedAt` = @CreatedAt, `ParentId` = @ParentId
WHERE `Id` = @Id;
""";

        AssertSqlAreEqual(expected, sql, "生成 Update SQL：排除条件字段和不可更新字段");
    }

    [TestMethod]
    public void GenerateUpdateSql_ShouldSkipNullValue() {
        TestEntity entity = new() {
            Id = 1,
            Code = "A001",
            Name = null,
            Status = 2,
            CreatedAt = new DateTime(2026, 3, 27, 12, 0, 0),
            ParentId = null
        };

        string sql = sqlGenerator.GenerateUpdateSql(entity, nameof(TestEntity.Id));

        string expected = """
UPDATE `test_table`
SET `Code` = @Code, `CreatedAt` = @CreatedAt
WHERE `Id` = @Id;
""";

        AssertSqlAreEqual(expected, sql, "生成 Update SQL：跳过 null 字段");
    }

    [TestMethod]
    public void GenerateUpdateSql_ShouldSkipFieldWhenSkipUpdateIfValueMatched() {
        SkipUpdateEntity entity = new() {
            Id = 1,
            Name = "涔先生",
            Score = 0
        };

        string sql = sqlGenerator.GenerateUpdateSql(entity, nameof(SkipUpdateEntity.Id));

        string expected = """
UPDATE `skip_update_table`
SET `Name` = @Name
WHERE `Id` = @Id;
""";

        AssertSqlAreEqual(expected, sql, "生成 Update SQL：命中 SkipUpdateIfValue 时跳过字段");
    }

    [TestMethod]
    public void GenerateUpdateSql_WhenNoColumnsToUpdate_ShouldThrow() {
        NoUpdatableEntity entity = new() {
            Id = 1,
            Status = 1
        };

        TestContext.WriteLine("[测试] 生成 Update SQL：无可更新字段时应抛出异常");

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(
            () => sqlGenerator.GenerateUpdateSql(entity, nameof(NoUpdatableEntity.Id)));

        TestContext.WriteLine("【Exception】:");
        TestContext.WriteLine(exception.Message);
        TestContext.WriteLine(new string('-', 50));
        Assert.Contains("没有可更新的字段", exception.Message);
    }

    [TestMethod]
    public void GenerateUpsertSql_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateUpsertSql<TestEntity>();

        string expected = """
INSERT INTO `test_table` (`Code`, `Name`, `Status`, `CreatedAt`, `ParentId`)
VALUES (@Code, @Name, @Status, @CreatedAt, @ParentId)
ON DUPLICATE KEY UPDATE
    `Code` = IF(@Code IS NOT NULL, @Code, `Code`),
    `Name` = IF(@Name IS NOT NULL, @Name, `Name`),
    `CreatedAt` = @CreatedAt,
    `ParentId` = IF(@ParentId IS NOT NULL, @ParentId, `ParentId`);
""";

        AssertSqlAreEqual(expected, sql, "生成 Upsert SQL：标准 ON DUPLICATE KEY UPDATE");
    }

    [TestMethod]
    public void GenerateUpsertSql_WithSkipUpdateIfValue_ShouldReturnExpectedSql() {
        string sql = sqlGenerator.GenerateUpsertSql<SkipUpdateEntity>();

        string expected = """
INSERT INTO `skip_update_table` (`Name`, `Score`)
VALUES (@Name, @Score)
ON DUPLICATE KEY UPDATE
    `Name` = IF(@Name IS NOT NULL, @Name, `Name`),
    `Score` = IF(@Score <> 0, @Score, `Score`);
""";

        AssertSqlAreEqual(expected, sql, "生成 Upsert SQL：支持 SkipUpdateIfValue");
    }

    [TestMethod]
    public void GenerateSelectByFieldSql_WithInvalidField_ShouldThrow() {
        TestContext.WriteLine("[测试] 生成 SelectByField SQL：字段不存在时应抛出异常");

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(
            () => sqlGenerator.GenerateSelectByFieldSql<TestEntity>("NotExists"));

        TestContext.WriteLine("【Exception】:");
        TestContext.WriteLine(exception.Message);
        TestContext.WriteLine(new string('-', 50));
        Assert.Contains("未找到字段", exception.Message);
    }

    [TestMethod]
    public void GenerateDeleteSql_WithoutConditionFields_ShouldThrow() {
        TestContext.WriteLine("[测试] 生成 Delete SQL：未提供条件字段时应抛出异常");

        ArgumentException exception = Assert.ThrowsExactly<ArgumentException>(
            () => sqlGenerator.GenerateDeleteSql<TestEntity>());

        TestContext.WriteLine("【Exception】:");
        TestContext.WriteLine(exception.Message);
        TestContext.WriteLine(new string('-', 50));
        Assert.Contains("必须至少提供一个条件字段", exception.Message);
    }

    private void AssertSqlAreEqual(string expected, string actual, string testDescription) {
        TestContext.WriteLine($"[测试] {testDescription}");
        TestContext.WriteLine("【Expected】:");
        TestContext.WriteLine(expected);
        TestContext.WriteLine("【Actual】:");
        TestContext.WriteLine(actual);
        TestContext.WriteLine(new string('-', 50));

        string normalizedExpected = NormalizeSql(expected);
        string normalizedActual = NormalizeSql(actual);

        Assert.AreEqual(normalizedExpected, normalizedActual);
    }

    private static string NormalizeSql(string sql) {
        return string.Join(
            " ",
            sql.Replace("\r", " ")
               .Replace("\n", " ")
               .Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    [Table("test_table", Comment = "测试表")]
    [Index("IX_Test_Code", "Code", Comment = "编码索引")]
    private sealed class TestEntity {
        [Column("Id", "INT", IsPrimaryKey = true, IsAutoIncrement = true, IsNullable = false, Comment = "主键")]
        public int Id { get; set; }

        [Column("Code", "VARCHAR(50)", IsNullable = false, IsUnique = true, Comment = "编码")]
        public string Code { get; set; } = string.Empty;

        [Column("Name", "VARCHAR(100)", Comment = "名称")]
        public string? Name { get; set; }

        [Column("Status", "INT", IsNullable = false, Default = "0", Comment = "状态", IsUpdatable = false)]
        public int Status { get; set; }

        [Column("CreatedAt", "DATETIME", IsNullable = false, Comment = "创建时间")]
        public DateTime CreatedAt { get; set; }

        [Column("ParentId", "INT", ForeignKeyTable = "parent_table", ForeignKeyColumn = "Id", Comment = "父级Id")]
        public int? ParentId { get; set; }
    }

    [Table("skip_update_table", Comment = "跳过更新测试表")]
    private sealed class SkipUpdateEntity {
        [Column("Id", "INT", IsPrimaryKey = true, IsAutoIncrement = true, IsNullable = false)]
        public int Id { get; set; }

        [Column("Name", "VARCHAR(50)", IsNullable = false)]
        public string Name { get; set; } = string.Empty;

        [Column("Score", "INT", IsNullable = false)]
        [SkipUpdateIfValue("0")]
        public int Score { get; set; }
    }

    [Table("no_updatable_table", Comment = "无可更新字段测试表")]
    private sealed class NoUpdatableEntity {
        [Column("Id", "INT", IsPrimaryKey = true, IsAutoIncrement = true, IsNullable = false)]
        public int Id { get; set; }

        [Column("Status", "INT", IsNullable = false, IsUpdatable = false)]
        public int Status { get; set; }
    }
}
