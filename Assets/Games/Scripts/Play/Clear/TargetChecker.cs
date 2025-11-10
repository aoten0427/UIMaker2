using UnityEngine;
using R3;
using System;
using System.Collections.Generic;
using System.Linq;

public class TargetChecker : ClearChecker
{
    private class TargetEntry
    {
        public ITarget Target;
        public ReactiveProperty<bool> State;
        public IDisposable DestroySub;
    }

    private readonly List<TargetEntry> m_targets = new();
    private IDisposable m_allCheckSub;

    public TargetChecker(ClearCenter clearCenter) : base(clearCenter)
    {
    }

    public override ClearType GetClearType()
    {
        return ClearType.TargetCheck;
    }

    /// <summary>
    /// ターゲット登録
    /// </summary>
    public ReactiveProperty<bool> Registration(ITarget target)
    {
        var state = new ReactiveProperty<bool>(false);
        var entry = new TargetEntry { Target = target, State = state };

        // ターゲット破棄イベントに購読
        entry.DestroySub = target.OnDestroyed
            .Subscribe(_ => OnTargetDestroyed(entry));

        m_targets.Add(entry);
        RebuildSubscription();
        return state;
    }

    /// <summary>
    /// ターゲットが破棄されたとき
    /// </summary>
    private void OnTargetDestroyed(TargetEntry entry)
    {
        entry.DestroySub?.Dispose();
        m_targets.Remove(entry);
        entry.State.Dispose();


        // 残りを再監視
        RebuildSubscription();

        // 全部消えた場合
        if (m_targets.Count == 0)
        {
            TaskComplete();
        }
    }

    /// <summary>
    /// 全てのターゲットが破壊
    /// </summary>
    public void TaskComplete()
    {
        clearCenter.SaveClearData(true);
    }

    /// <summary>
    /// CombineLatest購読の再構築
    /// </summary>
    private void RebuildSubscription()
    {
        m_allCheckSub?.Dispose();

        if (m_targets.Count == 0)
            return;

        m_allCheckSub = Observable
            .CombineLatest(m_targets.Select(t => t.State))
            .Select(states => states.All(s => s))
            .DistinctUntilChanged()
            .Where(allTrue => allTrue)
            .Subscribe(_ => TaskComplete());
    }

    /// <summary>
    /// 明示的な破棄処理
    /// </summary>
    public void Dispose()
    {
        m_allCheckSub?.Dispose();

        foreach (var e in m_targets)
        {
            e.DestroySub?.Dispose();
            e.State.Dispose();
        }

        m_targets.Clear();
    }
}
