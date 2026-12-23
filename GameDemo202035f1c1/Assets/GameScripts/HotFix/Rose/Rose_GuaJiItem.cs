using UnityEngine;

//自动挂机时,自动使用药剂和一键出售(开启挂机时挂载在角色身上)
public class Rose_GuaJiItem : MonoBehaviour
{
    private const float CheckTime = 1f;             //检测间隔
    private const float UseItemHpPro = 0.6f;        //低于此血量使用一个药剂
    private const float UseAllItemHpPro = 0.3f;     //低于此血量两个药剂一起使用
    private static readonly int[] SpaceList = { 9, 10, 1, 2, 3, 4, 5, 6, 7, 8 };       //检测药剂的格子顺序

    private Rose_Status roseStatus;
    private Rose_Proprety rosePropety;
    private float checkTimeSum;

    void Awake()
    {
        roseStatus = GetComponent<Rose_Status>();
        rosePropety = GetComponent<Rose_Proprety>();
    }

    void Update()
    {
        if (!roseStatus.AutomaticGuaJiStatus)
        {
            return;
        }

        checkTimeSum += Time.deltaTime;
        if (checkTimeSum < CheckTime)
        {
            return;
        }
        checkTimeSum = 0;

        if (roseStatus.RoseDeathStatus)
        {
            return;
        }

        if (Rose_GuaJiSetting.IfUseItem)
        {
            UseHpItem();
        }

        if (Rose_GuaJiSetting.IfSell && Game_PublicClassVar.Get_function_Rose.BagNullNum() <= 0)
        {
            SellItem();
        }
    }

    //按血量使用快捷栏内的恢复药剂,优先使用道具栏(9、10格),其次是放在技能栏内的药剂
    private void UseHpItem()
    {
        //吟唱中使用道具会打断技能
        if (roseStatus.RoseSingStatus || roseStatus.XuanYunStatus)
        {
            return;
        }

        float hpPro = (float)(int)rosePropety.Rose_HpNow / (int)rosePropety.Rose_Hp;
        if (hpPro > UseItemHpPro)
        {
            return;
        }

        //第一个药剂用完时才使用第二个,血量过低时一起使用
        int useNum = hpPro <= UseAllItemHpPro ? 2 : 1;
        for (int i = 0; i < SpaceList.Length && useNum > 0; i++)
        {
            if (UseSpaceItem(SpaceList[i]))
            {
                useNum = useNum - 1;
            }
        }
    }

    //使用格子内的恢复药剂,返回false表示没有可用的药剂(冷却中也算作可用)
    private bool UseSpaceItem(int space)
    {
        Transform gridTra = Game_PublicClassVar.Get_game_PositionVar.OBJ_UI_Set.GetComponent<UI_Set>().Obj_RoseSkillSet.transform.Find("UI_MainRoseSkill_" + space);
        MainUI_SkillGrid grid = gridTra != null ? gridTra.GetComponent<MainUI_SkillGrid>() : null;
        if (grid == null || string.IsNullOrEmpty(grid.SkillID) || !grid.SkillID.ToString().StartsWith("1") || !IfHpSkill(grid.UseSkillID) || Game_PublicClassVar.Get_function_Rose.ReturnBagItemNum(grid.SkillID) <= 0)
        {
            return false;
        }

        if (!grid.skillCDStatus && !grid.skillCDSelfStatus)
        {
            grid.cleckbutton();
        }
        return true;
    }

    //是否为恢复生命的药剂(生命药水、止血药、恢复药水、治愈药水)
    private bool IfHpSkill(string skillID)
    {
        int id;
        if (!int.TryParse(skillID, out id))
        {
            return false;
        }

        if ((id >= 60000001 && id <= 60000005) || (id >= 60000101 && id <= 60000105))
        {
            return true;
        }

        //61001001-61005002 初级到超级的恢复药水(尾号1)和治愈药水(尾号2)
        return id >= 61001001 && id <= 61005002 && (id % 1000 == 1 || id % 1000 == 2);
    }

    //出售白色和绿色品质的装备,镶嵌宝石的装备除外
    private void SellItem()
    {
        Game_PublicClassVar.Get_function_Rose.SellBagYiJianItemToMoney("3", true);
        if (Game_PublicClassVar.Get_function_Rose.BagNullNum() > 0)
        {
            Game_PublicClassVar.Get_function_UI.GameGirdHint_Front("背包已满,已自动一键出售装备!");
        }
    }
}
