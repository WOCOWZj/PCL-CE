using System;
using System.Collections.Generic;
using System.Linq;

namespace PCL.Core.App.IoC;

public static partial class DependencyGroups
{
    private static readonly AttributeTargets[] _TargetsToTry = [
        AttributeTargets.Method,
        AttributeTargets.Property,
        AttributeTargets.Class
    ];
    
    public static bool InvokeInjection(Delegate injection, string identifier, AttributeTargets targets)
    {
        // 完全没有该标识的注册项，说明没有任何类型被标记（例如当前仓库里没有任何
        // [RegisterRpc] 属性），属于「无需注入」而不是失败，直接视为成功。
        if (!_GroupMap.TryGetValue(identifier, out var groups)) return true;

        // 没有针对某个目标的注册项，说明该类型根本没有被标记（例如当前仓库里没有任何
        // [RegisterRpc] 属性），这属于「无需注入」而不是失败。此前这里直接返回 false，
        // 会让每次启动都打印一条「Dependency injection failed: rpc-property@...」告警并被
        // 当作 UI 提示弹出，属于误报。
        var targetGroups = new List<DependencyGroup>();
        foreach (var targetToTry in _TargetsToTry.Where(t => targets.HasFlag(t)))
        {
            if (groups.GetValueOrDefault(targetToTry) is { } group) targetGroups.Add(group);
        }

        foreach (var group in targetGroups) group.InvokeInjection(injection);
        return true;
    }
}
