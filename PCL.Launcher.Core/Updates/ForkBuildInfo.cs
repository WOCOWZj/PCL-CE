namespace PCL.Launcher.Core.Updates;

/// <summary>
/// 本 fork 构建时嵌入的发布标签，由 CI 在构建前写入本文件；本地构建保持为空字符串。
/// 用于判断「当前运行的改版构建」与远端最新 release 是否为同一份构建。
/// </summary>
/// <remarks>
/// 这里刻意使用 <c>static readonly</c> 而不是 <c>const</c>：
/// 若用 <c>const</c>，编译器会常量折叠 <see cref="HasBuildTag" /> 与
/// <see cref="DisableOfficialUpdate" />，使另一侧分支变成「不可达代码」（CS0162），
/// 而 CI 将警告视为错误，会导致所有构建失败。
/// </remarks>
public static class ForkBuildInfo
{
    /// <summary>例如 <c>v2.15.1-wocowzj.915f9f0</c>；本地构建为空字符串。</summary>
    public static readonly string BuildTag = "";

    /// <summary>是否为带标签的 CI 构建。本地构建返回 false。</summary>
    public static bool HasBuildTag => BuildTag.Length > 0;

    /// <summary>
    /// 本 fork 固定禁用上游官方自动更新：官方更新会下载官方 exe 并覆盖本改版，
    /// 导致去区域限制、关于页署名、改版更新卡片全部丢失。
    /// </summary>
    public static readonly bool DisableOfficialUpdate = true;
}
