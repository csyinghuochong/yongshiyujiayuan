using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>只有定义了 DouYin 宏的安卓包才打入巨量的转化 SDK 和分包 SDK，避免其他渠道包带上用不到的 SDK。</summary>
public class OceanEngineBuildFilter : IPreprocessBuildWithReport
{
    private static readonly string[] AarPaths =
    {
        "Assets/Plugins/Android/AppConvert-2.0.6.aar",
        "Assets/Plugins/Android/HumeSDK-1.1.1.aar",
    };

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android)
            return;

        foreach (string aarPath in AarPaths)
        {
            if (AssetImporter.GetAtPath(aarPath) is PluginImporter importer)
            {
                importer.SetIncludeInBuildDelegate(path =>
                    ScriptingDefineSymbols.HasScriptingDefineSymbol(BuildTargetGroup.Android, "DouYin"));
            }
            else
            {
                // 升级 SDK 改了文件名却没改这里时，过滤会失效，给出提示
                UnityEngine.Debug.LogWarning($"[OceanEngine] 未找到 {aarPath}，请检查打包过滤路径");
            }
        }
    }
}
