// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

namespace MAS.Database.DataAccess;

/// <summary>
/// 通用仓库抽象类，提供基础的数据库操作
/// </summary>
/// <typeparam name="TEntity">实体类型</typeparam>
public abstract class RepositoryBase<TEntity> : IRepository<TEntity> where TEntity : class, new() {
    private readonly IDbOperations _dbOperations;
    private readonly IEntityMapper<TEntity> _mapper;
    private readonly ISqlGenerator _sqlGenerator;

    #region 构造函数

    /// <summary>
    /// 构造函数，初始化 <see cref="RepositoryBase{TEntity}"/> 新实例
    /// </summary>
    protected RepositoryBase(
        IDbOperations dbOperations,
        ISqlGeneratorFactory sqlGeneratorFactory,
        IEntityMapper<TEntity> mapper) {
        _dbOperations = dbOperations;
        _mapper = mapper;
        _sqlGenerator = sqlGeneratorFactory.Create(_dbOperations.Configuration);
    }

    /// <summary>
    /// 构造函数，初始化 <see cref="RepositoryBase{TEntity}"/> 新实例
    /// </summary>
    protected RepositoryBase(IDbOperations dbOperations, ISqlGeneratorFactory sqlGenerator)
        : this(dbOperations, sqlGenerator, new DefaultEntityMapper<TEntity>()) {
    }

    #endregion

    #region 接口实现

    /// <inheritdoc/>
    public virtual async Task<int> AddAsync(TEntity entity) {
        return await ExecuteWithErrorHandlingAsync("AddAsync", async () => {
            var parameters = DaHelper.GetParametersFromEntity(entity);
            string sql = _sqlGenerator.GenerateInsertSql<TEntity>();

            return await _dbOperations.ExecuteCommandAsync(sql, command => {
                command.AddParameters(parameters);
            }).ConfigureAwait(false);
        }, entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<int> AddOrUpdateAsync(TEntity entity) {
        return await ExecuteWithErrorHandlingAsync("AddOrUpdateAsync", async () => {
            var parameters = DaHelper.GetParametersFromEntity(entity);
            string sql = _sqlGenerator.GenerateUpsertSql<TEntity>();

            return await _dbOperations.ExecuteCommandAsync(sql, command => {
                command.AddParameters(parameters);
            }).ConfigureAwait(false);
        }, entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<int> DeleteAsync(TEntity entity) {
        return await ExecuteWithErrorHandlingAsync("DeleteAsync", async () => {
            var parameters = DaHelper.GetParametersFromEntity(entity);
            string conditionField = EntityHelper.GetPrimaryKey<TEntity>();
            string sql = _sqlGenerator.GenerateDeleteSql<TEntity>(conditionField);

            return await _dbOperations.ExecuteCommandAsync(sql, command => {
                command.AddParameters(parameters);
            }).ConfigureAwait(false);
        }, entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync() {
        return await ExecuteWithErrorHandlingAsync("GetAllAsync", async () => {
            string sql = _sqlGenerator.GenerateSelectAllSql<TEntity>();

            return await _dbOperations.ExecuteQueryAsync(
                sql,
                _mapper.Map
            ).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<TEntity?> GetByIdAsync(int id) {
        return await ExecuteWithErrorHandlingAsync("GetByIdAsync", async () => {
            string conditionField = EntityHelper.GetPrimaryKey<TEntity>();
            string sql = _sqlGenerator.GenerateSelectByFieldSql<TEntity>(conditionField);

            return await _dbOperations.ExecuteSingleRowAsync(
                sql,
                _mapper.Map,
                command => {
                    command.AddParameter(conditionField, id);
                }
            ).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TEntity?> GetByFieldAsync(string fieldName, object value) {
        return await ExecuteWithErrorHandlingAsync("GetByUniqueKeyAsync", async () => {
            string sql = _sqlGenerator.GenerateSelectByFieldSql<TEntity>(fieldName);

            return await _dbOperations.ExecuteSingleRowAsync(
                sql,
                _mapper.Map,
                command => {
                    command.AddParameter(fieldName, value);
                }
            ).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<List<TEntity>> LoadTableDataAsync(TableQueryParameters parameters) {
        return await ExecuteWithErrorHandlingAsync("LoadTableDataAsync", async () => {
            string sql = parameters.BuildSelectSql(_dbOperations.Configuration.Type);
            return await _dbOperations.ExecuteQueryAsync(
                sql,
                command => {
                    command.AddQueryParameters(parameters);
                },
                _mapper.Map
            ).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<TAggregate?> GetAggregateValueAsync<TAggregate>(AggregateQueryParameters parameters) {
        return await ExecuteWithErrorHandlingAsync("GetAggregateValueAsync", async () => {
            string sql = parameters.BuildAggregateQuery(_dbOperations.Configuration.Type);

            return await _dbOperations.ExecuteScalarAsync<TAggregate?>(sql, command => {
                command.AddQueryParameters(parameters);
            }).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<IEnumerable<Dictionary<string, object>>> GetAggregateListAsync(AggregateQueryParameters parameters) {
        return await ExecuteWithErrorHandlingAsync("GetAggregateListAsync", async () => {
            string sql = parameters.BuildAggregateQuery(_dbOperations.Configuration.Type);

            return await _dbOperations.ExecuteQueryAsync(sql, command => {
                command.AddQueryParameters(parameters);
            }, reader => {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++) {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }

                return row;
            }).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<TEntity?> LoadSingleDataAsync(TableQueryParameters parameters) {
        return await ExecuteWithErrorHandlingAsync("LoadSingleDataAsync", async () => {
            var singleParameters = (TableQueryParameters)parameters.Clone();
            singleParameters.PageNumber = 1;
            singleParameters.PageSize = 1;

            string sql = singleParameters.BuildSelectSql(_dbOperations.Configuration.Type);

            return await _dbOperations.ExecuteSingleRowAsync(
                sql,
                selector: reader => _mapper.Map(reader),
                parameterSetter: command => {
                    command.AddQueryParameters(singleParameters);
                }
            ).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<int> UpdateAsync(TEntity entity) {
        return await ExecuteWithErrorHandlingAsync("UpdateAsync", async () => {
            var parameters = DaHelper.GetParametersFromEntity(entity);
            string conditionField = EntityHelper.GetPrimaryKey<TEntity>();
            string sql = _sqlGenerator.GenerateUpdateSql(entity, conditionField);

            return await _dbOperations.ExecuteCommandAsync(sql, command => {
                command.AddParameters(parameters);
            }).ConfigureAwait(false);
        }, entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<long> GetTotalRecordsAsync() {
        return await ExecuteWithErrorHandlingAsync("GetTotalRecordsAsync", async () => {
            DatabaseType databaseType = _dbOperations.Configuration.Type;
            string tableName = EntityHelper.GetTableName<TEntity>();
            string primaryKeyColumn = EntityHelper.GetPrimaryKey<TEntity>();

            string sql =
                $"SELECT COUNT({SqlIdentifierHelper.EscapeIdentifier(primaryKeyColumn, databaseType)}) " +
                $"FROM {SqlIdentifierHelper.EscapeIdentifier(tableName, databaseType)};";

            return await _dbOperations.ExecuteScalarAsync<long>(sql).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<int> AddAsync(object entity) {
        return await AddAsync((TEntity)entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<int> AddOrUpdateAsync(object entity) {
        return await AddOrUpdateAsync((TEntity)entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<int> DeleteAsync(object entity) {
        return await DeleteAsync((TEntity)entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<IEnumerable<object>> GetAllObjectAsync() {
        return await GetAllAsync().ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<object?> GetByIdObjectAsync(int id) {
        return await GetByIdAsync(id).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<object?> GetByFieldObjectAsync(string fieldName, object value) {
        return await GetByFieldAsync(fieldName, value).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<object?> GetByPropertyAsync(object entity) {
        return await GetByPropertyAsync((TEntity)entity).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public virtual async Task<List<object>> LoadTableDataObjectAsync(TableQueryParameters parameters) {
        var data = await LoadTableDataAsync(parameters).ConfigureAwait(false);
        return [.. data.Cast<object>()];
    }

    /// <inheritdoc/>
    public virtual async Task<int> UpdateObjectAsync(object entity) {
        return await UpdateAsync((TEntity)entity).ConfigureAwait(false);
    }

    #endregion

    #region 可重写方法

    /// <summary>
    /// 操作错误处理钩子
    /// </summary>
    /// <param name="operation">操作名称</param>
    /// <param name="exception">发生的异常</param>
    /// <param name="entity">相关的实体</param>
    /// <returns>表示异步操作任务</returns>
    protected virtual async Task OnErrorAsync(string operation, Exception exception, TEntity? entity) {
        await Task.CompletedTask.ConfigureAwait(false);
    }

    /// <summary>
    /// 操作成功处理钩子
    /// </summary>
    /// <param name="operation">操作名称</param>   
    /// <returns>表示异步操作任务</returns>
    protected virtual async Task OnSuccessAsync(string operation) {
        await Task.CompletedTask.ConfigureAwait(false);
    }

    #endregion

    #region 私有方法

    private async Task<T> ExecuteWithErrorHandlingAsync<T>(string operation, Func<Task<T>> action, TEntity? entity = null) {
        try {
            T result = await action().ConfigureAwait(false);
            await OnSuccessAsync(operation).ConfigureAwait(false);
            return result;
        } catch (Exception ex) {
            await OnErrorAsync(operation, ex, entity).ConfigureAwait(false);
            throw;
        }
    }

    #endregion
}
