// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Collections.Concurrent;

namespace MAS.Database;

internal sealed class DbOperationsProvider(IDbOperationsFactory dbOperationsFactory) : IDbOperationsProvider {
    private readonly IDbOperationsFactory _dbOperationsFactory = dbOperationsFactory;
    private readonly ConcurrentDictionary<string, Lazy<IDbOperations>> _dbOperationsMap = new(StringComparer.Ordinal);

    public int Count => _dbOperationsMap.Count;

    public event EventHandler<DbOperationsCreatedEventArgs>? DbOperationsCreated;
    public event EventHandler<DbOperationsRemovedEventArgs>? DbOperationsRemoved;

    public bool Contains(string instanceId) {
        return _dbOperationsMap.ContainsKey(instanceId);
    }

    public bool Contains(IDbOperations dbOperations) {
        string instanceId = dbOperations.Configuration.GetInstanceKey();
        if (!_dbOperationsMap.TryGetValue(instanceId, out Lazy<IDbOperations>? lazyDbOperations)) {
            return false;
        }

        return lazyDbOperations.IsValueCreated &&
               ReferenceEquals(lazyDbOperations.Value, dbOperations);
    }

    public IDbOperations GetOrCreate(IDbConfig config) {
        string instanceId = config.GetInstanceKey();
        Lazy<IDbOperations> newLazyDbOperations = new(
            () => _dbOperationsFactory.Create(config),
            LazyThreadSafetyMode.ExecutionAndPublication);

        Lazy<IDbOperations> lazyDbOperations = _dbOperationsMap.GetOrAdd(instanceId, newLazyDbOperations);
        IDbOperations dbOperations = lazyDbOperations.Value;

        if (ReferenceEquals(lazyDbOperations, newLazyDbOperations)) {
            OnDbOperationsCreated(dbOperations);
        }

        return dbOperations;
    }

    public TDbOperations GetOrCreate<TDbOperations>(IDbConfig config) where TDbOperations : class, IDbOperations {
        IDbOperations dbOperations = GetOrCreate(config);

        if (dbOperations is not TDbOperations typedDbOperations) {
            throw new InvalidCastException(
                $"数据库操作实例类型不匹配，实际类型为 {dbOperations.GetType().FullName}，目标类型为 {typeof(TDbOperations).FullName}");
        }

        return typedDbOperations;
    }

    public IDbOperations? Get(string instanceId) {
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceId);

        if (!_dbOperationsMap.TryGetValue(instanceId, out Lazy<IDbOperations>? lazyDbOperations)) {
            return null;
        }

        return lazyDbOperations.IsValueCreated ? lazyDbOperations.Value : null;
    }

    public TDbOperations? Get<TDbOperations>(string instanceId) where TDbOperations : class, IDbOperations {
        return Get(instanceId) as TDbOperations;
    }

    public IReadOnlyCollection<string> GetInstanceIds() {
        return [.. _dbOperationsMap.Keys];
    }

    public IReadOnlyCollection<IDbOperations> GetAll() {
        return [.. _dbOperationsMap.Values
            .Where(static x => x.IsValueCreated)
            .Select(static x => x.Value)];
    }

    public bool Remove(string instanceId) {
        if (!_dbOperationsMap.TryRemove(instanceId, out _)) {
            return false;
        }

        OnDbOperationsRemoved(instanceId);
        return true;
    }

    public bool Remove(IDbOperations dbOperations) {
        string instanceId = dbOperations.Configuration.GetInstanceKey();
        return Remove(instanceId);
    }

    public void Clear() {
        foreach (KeyValuePair<string, Lazy<IDbOperations>> item in _dbOperationsMap.ToArray()) {
            if (_dbOperationsMap.TryRemove(item.Key, out _)) {
                OnDbOperationsRemoved(item.Key);
            }
        }
    }

    #region Private Methods

    private void OnDbOperationsCreated(IDbOperations dbOperations) {
        DbOperationsCreated?.Invoke(this, new DbOperationsCreatedEventArgs(dbOperations));
    }

    private void OnDbOperationsRemoved(string instanceId) {
        DbOperationsRemoved?.Invoke(this, new DbOperationsRemovedEventArgs(instanceId));
    }

    #endregion
}
