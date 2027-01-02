using UnityEngine;

/// <summary>巨量引擎转化 SDK（AppConvert）初始化。只能在用户同意隐私协议之后调用。</summary>
public static class OceanEngineSDK
{
    private static bool _inited;

    public static void Init()
    {
#if DouYin && UNITY_ANDROID && !UNITY_EDITOR
        if (_inited)
            return;
        _inited = true;

        try
        {
            // 官方“接入方式 A”：传入前台 Activity，初始化后自动上报启动事件。
            // 该方式不要求在 Android 主线程调用，官方建议放在其他线程，这里直接用 Unity 脚本线程。
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var config = new AndroidJavaObject("com.bytedance.ads.convert.config.BDConvertConfig");
            config.Call("setEnableLog", Debug.isDebugBuild);

            // 参数顺序以 aar 内的方法签名为准：context, config, activity（文档示例的顺序不同）
            using var convertClass = new AndroidJavaClass("com.bytedance.ads.convert.BDConvert");
            using var convert = convertClass.GetStatic<AndroidJavaObject>("INSTANCE");
            convert.Call("init", activity, config, activity);
            Debug.Log("[OceanEngine] 转化 SDK 初始化完成");
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[OceanEngine] 转化 SDK 初始化失败：{ex.Message}");
        }
#endif
    }

    /// <summary>SDK 当前状态，用于日志排查。初始化结果和版本号都从 SDK 实际读取。</summary>
    public static string GetStatus()
    {
#if DouYin && UNITY_ANDROID && !UNITY_EDITOR
        using var convertClass = new AndroidJavaClass("com.bytedance.ads.convert.BDConvert");
        using var convert = convertClass.GetStatic<AndroidJavaObject>("INSTANCE");
        bool inited = convert.Call<long>("getInitTime") > 0; // 未初始化时为 -1

        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        using var packageManager = activity.Call<AndroidJavaObject>("getPackageManager");
        // 128 = PackageManager.GET_META_DATA
        using var appInfo = packageManager.Call<AndroidJavaObject>("getApplicationInfo", Application.identifier, 128);
        using var metaData = appInfo.Get<AndroidJavaObject>("metaData");
        string version = metaData.Call<string>("getString", "hume_convert.AppConvert.sdk.version");

        return $"初始化={(inited ? "成功" : "未完成")}，SDK 版本='{version}'，包名='{Application.identifier}'";
#else
        return "未接入";
#endif
    }
}
