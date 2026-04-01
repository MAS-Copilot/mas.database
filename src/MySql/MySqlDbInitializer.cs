// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using MySqlConnector;

namespace MAS.Database.MySql;

internal sealed class MySqlDbInitializer(IDbConfig config) : IDbInitializer {
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA2100:检查 SQL 查询是否存在安全漏洞", Justification = "<挂起>")]
    public async Task InitializeDatabaseAsync(IProgress<StepInfo>? progress = null, CancellationToken cts = default) {
        var step = new StepInfo { 
            Title = "Check and attempt to create the database", 
            Description = "Verify whether the target database exists; create it if it does not" 
        };
        step.Start();
        progress?.Report(step);
        await Task.Yield();

        string serverConnectionString = config.GetServerConnectionString();
        string databaseName = config.DatabaseName;

        try {
            await using var connection = new MySqlConnection(serverConnectionString);
            await connection.OpenAsync(cts);

            string checkSql = $"SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @dbName;";
            await using var checkCommand = new MySqlCommand(checkSql, connection);
            _ = checkCommand.Parameters.AddWithValue("@dbName", databaseName);
            if (await checkCommand.ExecuteScalarAsync(cts) != null) {
                step.Complete();
                return;
            }

            string createSql = $"CREATE DATABASE IF NOT EXISTS `{databaseName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
            await using var createCommand = new MySqlCommand(createSql, connection);
            _ = await createCommand.ExecuteNonQueryAsync(cts);
            step.Complete();
        } catch (Exception ex) {
            step.Fail();
            step.Description = ex.Message;
            throw;
        }
    }
}
