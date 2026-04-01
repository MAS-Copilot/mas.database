// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

namespace MAS.Database;

/// <summary>
/// 数据库初始化接口
/// </summary>
public interface IDbInitializer {
    /// <summary>
    /// 异步初始化数据库
    /// </summary>
    /// <param name="progress">用于报告每一步状态的回调</param>
    /// <remarks>如果数据库不存在则创建，存在则跳过</remarks>
    /// <param name="cts">取消令牌</param>
    Task InitializeDatabaseAsync(IProgress<StepInfo>? progress = default, CancellationToken cts = default);
}
