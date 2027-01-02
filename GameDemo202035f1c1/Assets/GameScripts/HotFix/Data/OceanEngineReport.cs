using UnityEngine;

/// <summary>巨量引擎转化事件上报。非 DouYin 安卓包调用时不做任何事。</summary>
public static class OceanEngineReport
{
    private const string RegisteredKey = "OceanEngine_Registered";
    private const string LastOrderKey = "OceanEngine_LastOrder";

    /// <summary>打印转化 SDK 状态，只用于排查，出错不影响登录流程。</summary>
    public static void LogStatus()
    {
#if DouYin && UNITY_ANDROID
        if (Define.IsEditor)
            return;

        try
        {
            LogStatusInternal();
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[OceanEngine] 读取转化 SDK 状态失败：{ex.Message}");
        }
#endif
    }

#if DouYin && UNITY_ANDROID
    // 单独成一个方法：旧安装包的 Loader 里没有 OceanEngineSDK，异常要能被上面的 catch 接住
    private static void LogStatusInternal()
    {
        Debug.Log($"[OceanEngine] {OceanEngineSDK.GetStatus()}");
    }
#endif

    /// <summary>创建角色。游戏没有独立的账号注册，本机首次创建角色同时视为注册。</summary>
    public static void OnCreateRole(string roleId)
    {
#if DouYin && UNITY_ANDROID
        if (Define.IsEditor)
            return;

        if (PlayerPrefs.GetInt(RegisteredKey) == 0 && Report("onEventRegister", "device", true))
        {
            PlayerPrefs.SetInt(RegisteredKey, 1);
            PlayerPrefs.Save();
        }

        Report("onCreateGameRoleEvent", roleId);
#endif
    }

    /// <summary>支付成功（服务器已确认到账）。</summary>
    /// <param name="orderId">订单号，用于防止同一订单重复上报</param>
    /// <param name="amountYuan">金额，单位元</param>
    /// <param name="payChannel">支付渠道：alipay / wechat</param>
    public static void OnPurchase(string orderId, int amountYuan, string payChannel)
    {
#if DouYin && UNITY_ANDROID
        if (Define.IsEditor)
            return;

        if (amountYuan <= 0)
        {
            Debug.Log($"[OceanEngine] 金额不足 1 元，不上报，订单={orderId}");
            return;
        }

        if (!string.IsNullOrEmpty(orderId) && PlayerPrefs.GetString(LastOrderKey) == orderId)
            return;

        if (Report("onEventPurchase", "diamond", "钻石", amountYuan.ToString(), 1, payChannel, "¥", true, amountYuan))
        {
            PlayerPrefs.SetString(LastOrderKey, orderId ?? string.Empty);
            PlayerPrefs.Save();
        }
#endif
    }

#if DouYin && UNITY_ANDROID
    private static bool Report(string method, params object[] args)
    {
        try
        {
            using var helper = new AndroidJavaClass("com.bytedance.ads.convert.event.ConvertReportHelper");
            helper.CallStatic(method, args);
            Debug.Log($"[OceanEngine] 已提交事件 {method}");
            return true;
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[OceanEngine] 事件 {method} 上报失败：{ex.Message}");
            return false;
        }
    }
#endif
}
