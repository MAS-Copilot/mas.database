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
using System.Data;

namespace MAS.Database.MySql;

internal sealed class MySqlOperations(IDbConfig dbConfig) : IMySqlOperations {
    private readonly IDbConfig _dbConfig = dbConfig;

    public IDbConfig Configuration => _dbConfig;

    public async Task<IDbTransaction> BeginTransactionAsync(CancellationToken token = default) {
        var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        try {
            return await connection.BeginTransactionAsync(token).ConfigureAwait(false);
        } catch {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    public void CommitTransaction(IDbTransaction transaction) {
        ArgumentNullException.ThrowIfNull(transaction);

        if (transaction.Connection == null) {
            throw new InvalidOperationException("事务关联的数据库连接无效");
        }

        IDbConnection connection = transaction.Connection;
        try {
            transaction.Commit();
        } finally {
            transaction.Dispose();
            connection.Dispose();
        }
    }

    public void RollbackTransaction(IDbTransaction transaction) {
        ArgumentNullException.ThrowIfNull(transaction);

        if (transaction.Connection == null) {
            throw new InvalidOperationException("事务关联的数据库连接无效");
        }

        IDbConnection connection = transaction.Connection;
        try {
            transaction.Rollback();
        } finally {
            transaction.Dispose();
            connection.Dispose();
        }
    }

    public async Task<int> ExecuteCommandAsync(string sql, CancellationToken token = default) {
        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql);
        return await command.ExecuteNonQueryAsync(token).ConfigureAwait(false);
    }

    public async Task<int> ExecuteCommandAsync(
        string sql,
        Action<IDbCommand> parameterSetter,
        CancellationToken token = default) {
        ArgumentNullException.ThrowIfNull(parameterSetter);

        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql);
        parameterSetter(command);
        return await command.ExecuteNonQueryAsync(token).ConfigureAwait(false);
    }

    public async Task<int> ExecuteCommandAsync(
        string sql,
        Action<IDbCommand> parameterSetter,
        IDbTransaction transaction,
        CancellationToken token = default) {
        ArgumentNullException.ThrowIfNull(parameterSetter);

        var mySqlTransaction = ValidateTransaction(transaction);
        await using var command = CreateCommand(mySqlTransaction, sql);
        parameterSetter(command);
        return await command.ExecuteNonQueryAsync(token).ConfigureAwait(false);
    }

    public async Task<long> ExecuteInsertAndReturnIdAsync(
        string sql,
        Action<IDbCommand> parameterSetter,
        CancellationToken token = default) {
        ArgumentNullException.ThrowIfNull(parameterSetter);

        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql);
        parameterSetter(command);
        _ = await command.ExecuteNonQueryAsync(token).ConfigureAwait(false);
        return command.LastInsertedId;
    }

    public async Task ExecuteInTransactionAsync(
        Func<IDbTransaction, Task> transactionWork,
        CancellationToken token = default) {
        ArgumentNullException.ThrowIfNull(transactionWork);

        IDbTransaction transaction = await BeginTransactionAsync(token).ConfigureAwait(false);
        try {
            await transactionWork(transaction).ConfigureAwait(false);
            CommitTransaction(transaction);
        } catch {
            try {
                RollbackTransaction(transaction);
            } catch {

            }

            throw;
        }
    }

    public async Task<List<T>> ExecuteQueryAsync<T>(
        string sql,
        Func<IDataReader, T> selector,
        CancellationToken token = default) {
        ArgumentNullException.ThrowIfNull(selector);

        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql);
        return await ReadListAsync(command, selector, token).ConfigureAwait(false);
    }

    public async Task<List<T>> ExecuteQueryAsync<T>(
        string sql,
        Action<IDbCommand> parameterSetter,
        Func<IDataReader, T> selector,
        CancellationToken token = default) {
        ArgumentNullException.ThrowIfNull(parameterSetter);
        ArgumentNullException.ThrowIfNull(selector);

        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql);
        parameterSetter(command);
        return await ReadListAsync(command, selector, token).ConfigureAwait(false);
    }

    public async Task<T> ExecuteScalarAsync<T>(
        string sql,
        Action<IDbCommand>? parameterSetter = null,
        CancellationToken token = default) {
        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql);
        parameterSetter?.Invoke(command);

        object? result = await command.ExecuteScalarAsync(token).ConfigureAwait(false);
        if (result == null || result == DBNull.Value) {
            return default!;
        }

        Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        return (T)Convert.ChangeType(result, targetType);
    }

    public async Task<T?> ExecuteSingleRowAsync<T>(
        string sql,
        Func<IDataReader, T> selector,
        Action<IDbCommand>? parameterSetter = null,
        CancellationToken token = default) {
        ArgumentNullException.ThrowIfNull(selector);

        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, sql);
        parameterSetter?.Invoke(command);

        await using var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
        if (await reader.ReadAsync(token).ConfigureAwait(false)) {
            return selector(reader);
        }

        return default;
    }

    public async Task<bool> TestDatabaseConnectionAsync(CancellationToken token = default) {
        try {
            await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
            return true;
        } catch (OperationCanceledException) {
            throw;
        } catch {
            return false;
        }
    }

    public async Task VerifyDatabaseConnectionAsync(CancellationToken token = default) {
        await using var connection = await OpenConnectionAsync(token).ConfigureAwait(false);
        await using var command = CreateCommand(connection, "SELECT 1");
        _ = await command.ExecuteScalarAsync(token).ConfigureAwait(false);
    }

    public async Task<List<string>> GetAllTableNamesAsync() {
        return await ExecuteQueryAsync(
            MySqlMetadataQueries.GET_ALL_TABLE_NAMES,
            cmd => cmd.Parameters.Add(new MySqlParameter("@DatabaseName", Configuration.DatabaseName)),
            reader => reader.GetString(0)).ConfigureAwait(false);
    }

    public async Task<List<string>> GetAllViewNamesAsync() {
        return await ExecuteQueryAsync(
            MySqlMetadataQueries.GET_ALL_VIEW_NAMES,
            cmd => cmd.Parameters.Add(new MySqlParameter("@DatabaseName", Configuration.DatabaseName)),
            reader => reader.GetString(0)).ConfigureAwait(false);
    }

    public async Task<List<string>> GetAllStoredProceduresAsync() {
        return await ExecuteQueryAsync(
            MySqlMetadataQueries.GET_ALL_STORED_PROCEDURES,
            cmd => cmd.Parameters.Add(new MySqlParameter("@DatabaseName", Configuration.DatabaseName)),
            reader => reader.GetString(0)).ConfigureAwait(false);
    }

    public async Task<List<string>> GetAllFunctionsAsync() {
        return await ExecuteQueryAsync(
            MySqlMetadataQueries.GET_ALL_FUNCTIONS,
            cmd => cmd.Parameters.Add(new MySqlParameter("@DatabaseName", Configuration.DatabaseName)),
            reader => reader.GetString(0)).ConfigureAwait(false);
    }

    #region 私有方法

    private async Task<MySqlConnection> OpenConnectionAsync(CancellationToken token) {
        var connection = new MySqlConnection(Configuration.GetConnectionString());
        await connection.OpenAsync(token).ConfigureAwait(false);
        return connection;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Security",
        "CA2100:Review SQL queries for security vulnerabilities",
        Justification = "All SQL commands are parameterized via parameterSetter.")]
    private static MySqlCommand CreateCommand(MySqlConnection connection, string sql) {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        return new MySqlCommand(sql, connection);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Security",
        "CA2100:Review SQL queries for security vulnerabilities",
        Justification = "All SQL commands are parameterized via parameterSetter.")]
    private static MySqlCommand CreateCommand(MySqlTransaction transaction, string sql) {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        if (transaction.Connection == null) {
            throw new InvalidOperationException("事务关联的数据库连接无效");
        }

        return new MySqlCommand(sql, transaction.Connection, transaction);
    }

    private static MySqlTransaction ValidateTransaction(IDbTransaction transaction) {
        ArgumentNullException.ThrowIfNull(transaction);

        if (transaction is not MySqlTransaction mySqlTransaction) {
            throw new ArgumentException("事务类型必须为 MySqlTransaction", nameof(transaction));
        }

        if (mySqlTransaction.Connection == null) {
            throw new InvalidOperationException("事务关联的数据库连接无效");
        }

        return mySqlTransaction;
    }

    private static async Task<List<T>> ReadListAsync<T>(
        MySqlCommand command,
        Func<IDataReader, T> selector,
        CancellationToken token) {
        var results = new List<T>();

        await using var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
        while (await reader.ReadAsync(token).ConfigureAwait(false)) {
            results.Add(selector(reader));
        }

        return results;
    }

    #endregion
}
