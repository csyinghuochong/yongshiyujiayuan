using UnityEngine;

/// <summary>首次在主线程访问时读取并缓存 Android 分包信息。</summary>
public static class HumeSDK
{
    private static string _channel = null; // null 表示尚未读取，空字符串是有效的读取结果。
    private static string _version = string.Empty;

    public static string Channel
    {
        get
        {
            ReadIfNeeded();
            return _channel ?? string.Empty;
        }
    }

    public static string Version
    {
        get
        {
            ReadIfNeeded();
            return _version;
        }
    }

    private static void ReadIfNeeded()
    {
#if DouYin && UNITY_ANDROID
        if (_channel != null)
            return;

        try
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var context = activity.Call<AndroidJavaObject>("getApplicationContext");
            using var sdk = new AndroidJavaClass("com.bytedance.hume.readapk.HumeSDK");
            _channel = sdk.CallStatic<string>("getChannel", context) ?? string.Empty;
            _version = sdk.CallStatic<string>("getVersion") ?? string.Empty;
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[Hume] 读取分包信息失败：{ex.Message}");
        }
#endif
    }
}
