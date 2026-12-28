using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;
using Newtonsoft.Json.Linq;
using System;

public class GooglePay : MonoBehaviour, IStoreListener
{

    private IStoreController mStoreController;
    private IExtensionProvider mExtensionProvider;
    ConfigurationBuilder builder;

    private const string GrantedKey = "GooglePayGrantedOrder";      //本机已经发过钻石的订单
    private const float ResendTime = 10f;                           //没有收到服务器结果时的重发间隔

    private bool isInitializing;        //正在初始化支付,等待谷歌商店返回

    //已付款但还没有发钻石的订单,key为商品ID
    private Dictionary<string, PendingOrder> pendingOrders = new Dictionary<string, PendingOrder>();
    private float resendTimeSum;

    private class PendingOrder
    {
        public Product product;
        public string orderID;      //谷歌订单号,促销码等订单没有订单号
        public string sendStr;      //提交给服务器的消息
    }

    void Start()
    {
        if (EventHandle.IsQudaoPackage())
            return;

    //如果是IOS则卸载脚本
#if UNITY_IPHONE
        Destroy(this);
#endif

        if (mStoreController == null)
        {
            InitPurchasing();
        }
    }

    void Update()
    {
        if (pendingOrders.Count == 0)
            return;

        resendTimeSum = resendTimeSum + Time.deltaTime;
        if (resendTimeSum >= ResendTime)
        {
            SendAllPending();
        }
    }


    //初始化
    public void InitPurchasing()
    {
#if UNITY_ANDROID

        Debug.Log("开始初始化支付...");
        if (IsInitialized())
        {
            return;
        }

        builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        builder.AddProduct("pay_1", ProductType.Consumable);
        builder.AddProduct("pay_2", ProductType.Consumable);
        builder.AddProduct("pay_3", ProductType.Consumable);
        builder.AddProduct("pay_4", ProductType.Consumable);
        builder.AddProduct("pay_5", ProductType.Consumable);
        builder.AddProduct("pay_6", ProductType.Consumable);
        builder.AddProduct("pay_7", ProductType.Consumable);
        builder.AddProduct("pay_8", ProductType.Consumable);

        isInitializing = true;
        UnityPurchasing.Initialize(this, builder);
#endif
    }


    //购买
    public void BuyProduct(string payStr)
    {
        try
        {
            Debug.Log("点击购买道具链接..." + payStr);

            //上一笔同样的商品还没有到账,先处理完才能再次购买
            if (pendingOrders.ContainsKey(payStr))
            {
                ShowPayBusyHint();
                SendAllPending();
                return;
            }

            if (IsInitialized())
            {
                Debug.Log("点击购买道具链接22222...");
                Product produdt = mStoreController.products.WithID(payStr);
                if (produdt != null && produdt.availableToPurchase)
                {
                    Debug.Log("点击购买道具链接33333...");
                    mStoreController.InitiatePurchase(produdt);
                    Debug.Log("ssss = " + produdt.metadata.localizedPrice);
                    Debug.Log("发送购买消息...");
                }
                else
                {
                    Debug.LogWarning("谷歌商店没有返回此商品,请检查后台是否已创建并启用:" + payStr);
                    ShowPayBusyHint();
                }
            }
            else
            {
                Debug.LogWarning("谷歌支付未初始化成功,无法购买 isInitializing = " + isInitializing);
                ShowPayBusyHint();

                //之前初始化失败的,重新初始化一次,玩家稍后可再次点击
                if (!isInitializing)
                {
                    InitPurchasing();
                }
            }
        }
        catch(Exception ex) {
            Debug.Log("谷歌支付报错:" + ex);
        }

    }


    //提示玩家稍后再支付
    private void ShowPayBusyHint()
    {
        string langStrHint = LanguageManager.Instance.LoadLocalizationHint("hint_31");
        Game_PublicClassVar.Get_function_UI.GameGirdHint_Front(langStrHint);
    }


    //恢复购买
    public void ReSotre()
    {
        if (!IsInitialized())
        {
            return;
        }

        if (mExtensionProvider != null
            && (Application.platform == RuntimePlatform.IPhonePlayer
                || Application.platform == RuntimePlatform.OSXPlayer))
        {
            var apple = mExtensionProvider.GetExtension<IAppleExtensions>();
            apple.RestoreTransactions((result) => {
                // Restore purchases initiated. See ProcessPurchase for any restored transacitons.
            });
        }
    }

    private bool IsInitialized()
    {
        return mStoreController != null && mExtensionProvider != null;
    }


    //---------------IStoreListener的四个接口的实现-----------

    //初始化成功
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("初始化变量值...." + controller.products.all);
        mStoreController = controller;
        mExtensionProvider = extensions;
        isInitializing = false;

        foreach (Product product in controller.products.all)
        {
            Debug.Log("谷歌商品:" + product.definition.id + " 可购买:" + product.availableToPurchase + " 价格:" + product.metadata.localizedPriceString);
        }
    }

    //初始化失败
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        OnInitializeFailed(error, null);
    }

    //新版IAP只会回调这个带message的接口
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        isInitializing = false;
        Debug.LogWarning("谷歌支付初始化失败：" + error + " " + message);
    }

    //购买失败
    public void OnPurchaseFailed(Product i, PurchaseFailureReason p)
    {
        Debug.Log("支付失败...");
        Debug.Log(i.definition.id + "\n" + p);
    }


    //购买成功的回调,之前没有到账的订单在初始化后也会再次回调
    //这里先不完成订单,等服务器验证并发完钻石后再完成;一直没有完成的订单谷歌会自动退款
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
    {
        //充值界面已经关闭,下次打开时谷歌会再次回调
        if (this == null)
            return PurchaseProcessingResult.Pending;

        Product product = e.purchasedProduct;
        Debug.Log("谷歌付款成功,等待服务器验证:" + product.definition.id + " " + product.metadata.localizedPriceString);

        try
        {
            PendingOrder order = CreatePendingOrder(product);
            pendingOrders[product.definition.id] = order;
            this.GetComponent<GamePayLinkServer>().SendToServer(order.sendStr);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("读取谷歌订单报错:" + ex);
        }
        return PurchaseProcessingResult.Pending;
    }


    //重新提交所有没有到账的订单
    public void SendAllPending()
    {
        resendTimeSum = 0;
        foreach (PendingOrder order in pendingOrders.Values)
        {
            this.GetComponent<GamePayLinkServer>().SendToServer(order.sendStr);
        }
    }


    //取出谷歌的订单内容和签名,用于服务器验证
    private PendingOrder CreatePendingOrder(Product product)
    {
        JObject payload = JObject.Parse((string)JObject.Parse(product.receipt)["Payload"]);
        string orderJson = (string)payload["json"];     //签名对应的是原文,不能重新生成
        string signature = (string)payload["signature"];
        string orderBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(orderJson));
        string zhanghaoID = Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ZhangHaoID", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseData");

        PendingOrder order = new PendingOrder();
        order.product = product;
        order.orderID = (string)JObject.Parse(orderJson)["orderId"];
        //参数：协议号,账号ID,平台ID,交易金额,交易状态,商品ID,订单内容(Base64),谷歌签名
        order.sendStr = "GooglePay," + zhanghaoID + ",4,0,1," + product.definition.id + "," + orderBase64 + "," + signature;
        return order;
    }


    //服务器验证通过,发放钻石
    public void OnServerSuccess(string productID, string orderID)
    {
        if (!IsGranted(orderID))
        {
            string payValue = GetPayValue(productID);
            int oldRmb = Game_PublicClassVar.Get_function_Rose.GetRoseRMB();
            try
            {
                Game_PublicClassVar.Get_game_PositionVar.PayStr = "1;支付成功";
                Game_PublicClassVar.Get_game_PositionVar.PayDingDanIDNow = orderID;
                Game_PublicClassVar.Get_function_Rose.GamePay(payValue, orderID);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("谷歌订单发放钻石报错:" + ex);
            }

            //钻石没有增加,保留订单,之后会重新提交
            if (Game_PublicClassVar.Get_function_Rose.GetRoseRMB() <= oldRmb)
            {
                Debug.LogWarning("谷歌订单钻石没有到账:" + orderID);
                return;
            }

            SaveGranted(orderID);
        }

        this.GetComponent<GamePayLinkServer>().SendToServer("GetPay," + orderID);
        FinishPending(productID, orderID);
    }


    //服务器返回之前已经发放过,只需要完成订单
    public void OnServerDone(string productID, string orderID)
    {
        FinishPending(productID, orderID);
    }


    //服务器验证失败
    public void OnServerError(string productID, string error)
    {
        Debug.LogWarning("谷歌订单验证失败:" + productID + " " + error);
        ShowPayBusyHint();

        //服务器临时出错的会继续重发,其他的不再重发
        if (error != "ServerError" && error != "ErrorSave")
        {
            pendingOrders.Remove(productID);
        }
    }


    //通知谷歌订单已完成,完成后才可以再次购买同一商品
    private void FinishPending(string productID, string orderID)
    {
        PendingOrder order;
        if (!pendingOrders.TryGetValue(productID, out order))
            return;

        //重发时可能收到上一笔订单的重复回复,不能把新订单当成已完成
        if (!string.IsNullOrEmpty(order.orderID) && order.orderID != orderID)
            return;

        pendingOrders.Remove(productID);
        mStoreController.ConfirmPendingPurchase(order.product);
        Debug.Log("谷歌订单完成:" + productID + " " + orderID);
    }


    private bool IsGranted(string orderID)
    {
        return Array.IndexOf(PlayerPrefs.GetString(GrantedKey).Split(';'), orderID) >= 0;
    }


    //只保留最近50个订单
    private void SaveGranted(string orderID)
    {
        List<string> orderList = new List<string>(PlayerPrefs.GetString(GrantedKey).Split(';'));
        orderList.Add(orderID);
        if (orderList.Count > 50)
        {
            orderList.RemoveRange(0, orderList.Count - 50);
        }
        PlayerPrefs.SetString(GrantedKey, string.Join(";", orderList.ToArray()));
        PlayerPrefs.Save();
    }


    //商品ID对应的充值档位
    private string GetPayValue(string productID)
    {
        switch (productID)
        {
            case "pay_1":
                return "6";
            case "pay_2":
                return "30";
            case "pay_3":
                return "50";
            case "pay_4":
                return "98";
            case "pay_5":
                return "198";
            case "pay_6":
                return "298";
            case "pay_7":
                return "488";
            case "pay_8":
                return "648";
        }
        return "0";
    }
}
