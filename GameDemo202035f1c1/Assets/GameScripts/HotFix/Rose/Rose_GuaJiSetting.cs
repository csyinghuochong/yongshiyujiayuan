using System.Collections.Generic;
using UnityEngine;

//挂机设置(存储在本地,每个存档独立)
public static class Rose_GuaJiSetting
{
    public const int SkillNumMax = 8;               //技能顺序数量,对应主界面1-8格技能栏(9、10格为道具)

    private const string SellKey = "GuaJiSell";                 //背包满时自动一键出售
    private const string RangeKey = "GuaJiRange";               //原地挂机
    private const string UseItemKey = "GuaJiAutoUseItem";       //自动使用药剂
    private const string SkillKey = "GuaJiSkillOrder";          //技能释放顺序

    public static bool IfSell
    {
        get { return ReadOpen(SellKey); }
        set { WriteOpen(SellKey, value); }
    }

    //开启后只攻击挂机点附近的怪物,关闭时自动寻找怪物
    public static bool IfRange
    {
        get { return ReadOpen(RangeKey); }
        set { WriteOpen(RangeKey, value); }
    }

    public static bool IfUseItem
    {
        get { return ReadOpen(UseItemKey); }
        set { WriteOpen(UseItemKey, value); }
    }

    //读取技能释放顺序,固定返回8个位置,值为技能栏格子ID(1-8),-1表示空位(例如 3@1@-1@2@-1@-1@-1@-1)
    public static List<int> LoadSkillOrder()
    {
        List<int> orderList = new List<int>();
        string[] spaceList = PlayerPrefs.GetString(GetKey(SkillKey), "").Split('@');
        for (int i = 0; i < SkillNumMax; i++)
        {
            int space;
            bool ifHave = i < spaceList.Length && int.TryParse(spaceList[i], out space) && space >= 1 && space <= SkillNumMax && !orderList.Contains(space);
            orderList.Add(ifHave ? int.Parse(spaceList[i]) : -1);
        }
        return orderList;
    }

    public static void SaveSkillOrder(List<int> orderList)
    {
        PlayerPrefs.SetString(GetKey(SkillKey), string.Join("@", orderList));
        PlayerPrefs.Save();
    }

    //获取技能栏格子内的技能ID,空格子返回空
    public static string GetSpaceSkillID(int space)
    {
        if (space < 1 || space > SkillNumMax)
        {
            return "";
        }
        string skillID = Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("MainSkillUI_" + space, "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig");
        return !string.IsNullOrEmpty(skillID) && skillID.StartsWith("6") ? skillID : "";
    }

    //当前地图是否可以挂机,只有章节地图可以(10001-60004)
    public static bool IfGuaJiMap()
    {
        int mapID;
        string mapName = Application.loadedLevelName;
        return mapName.Length == 5 && int.TryParse(mapName, out mapID);
    }

    private static string GetKey(string key)
    {
        return key + "_" + Game_PublicClassVar.Get_wwwSet.NowSelectFileName;
    }

    private static bool ReadOpen(string key)
    {
        return PlayerPrefs.GetInt(GetKey(key), 0) == 1;
    }

    private static void WriteOpen(string key, bool ifOpen)
    {
        PlayerPrefs.SetInt(GetKey(key), ifOpen ? 1 : 0);
        PlayerPrefs.Save();
    }
}
