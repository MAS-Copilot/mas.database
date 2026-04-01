// =============================================================================
// MAS.Communication
// https://www.mas-automation.com/
//
// Copyright 2026 MAS (厦门威光) Corporation
//
// Licensed under the Apache License, Version 2.0
// See LICENSE file in the project root for full license information.
// =============================================================================

using System.Diagnostics;

namespace MAS.Database;

/// <summary>
/// 表示一个步骤信息数据模型
/// </summary>
public sealed class StepInfo {
    private readonly Stopwatch _stopwatch = new();

    /// <summary>
    /// 获取或设置步骤标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置步骤描述
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// 获取当前步骤是否处于活跃状态
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 获取当前步骤是否已完成
    /// </summary>
    public bool IsCompleted { get; private set; }

    /// <summary>
    /// 获取当前步骤是否已失败
    /// </summary>
    public bool IsFailed { get; private set; }

    /// <summary>
    /// 获取步骤持续时间（毫秒）
    /// </summary>
    public double? Duration { get; private set; }

    /// <summary>
    /// 开始当前步骤
    /// </summary>
    public void Start() {
        if (IsActive) {
            return;
        }

        IsActive = true;
        IsCompleted = false;
        IsFailed = false;
        Duration = null;

        _stopwatch.Reset();
        _stopwatch.Start();
    }

    /// <summary>
    /// 标记当前步骤为完成
    /// </summary>
    public void Complete() {
        if (!IsCompleted && !IsFailed) {
            StopTiming();
        }

        IsActive = false;
        IsCompleted = true;
        IsFailed = false;
    }

    /// <summary>
    /// 标记当前步骤为失败
    /// </summary>
    public void Fail() {
        if (!IsCompleted && !IsFailed) {
            StopTiming();
        }

        IsActive = false;
        IsCompleted = false;
        IsFailed = true;
    }

    /// <summary>
    /// 重置当前步骤状态
    /// </summary>
    public void Reset() {
        _stopwatch.Reset();

        IsActive = false;
        IsCompleted = false;
        IsFailed = false;
        Duration = null;
    }

    private void StopTiming() {
        _stopwatch.Stop();
        Duration = _stopwatch.Elapsed.TotalMilliseconds;
    }
}
