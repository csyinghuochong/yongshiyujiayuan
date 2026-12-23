using System.Collections.Generic;
using UnityEngine;

//自动挂机时,按照玩家设置的顺序循环释放快捷栏技能(开启挂机时挂载在角色身上)
public class Rose_GuaJiSkill : MonoBehaviour
{
    private const float CheckTime = 0.5f;           //检测释放间隔
    private const float SelectTime = 0.1f;          //指向性技能从按下到松开的时间

    private Rose_Status roseStatus;
    private float checkTimeSum;
    private int orderIndex;                         //下一个要释放的顺序位置
    private MainUI_SkillGrid selectGrid;            //已按下,等待松开的指向性技能
    private float selectTimeSum;

    void Awake()
    {
        roseStatus = GetComponent<Rose_Status>();
    }

    //放在LateUpdate中执行,保证技能格子先刷新完自身状态
    void LateUpdate()
    {
        //松开指向性技能(挂机中途被关闭也需要松开,否则施法状态会一直保留)
        if (selectGrid != null)
        {
            selectTimeSum += Time.deltaTime;
            if (selectTimeSum >= SelectTime)
            {
                MainUI_SkillGrid grid = selectGrid;
                selectGrid = null;
                grid.OnPointUp();
            }
            return;
        }

        if (!roseStatus.AutomaticGuaJiStatus)
        {
            checkTimeSum = 0;
            orderIndex = 0;
            return;
        }

        checkTimeSum += Time.deltaTime;
        if (checkTimeSum < CheckTime)
        {
            return;
        }
        checkTimeSum = 0;

        if (IfCanUseSkill())
        {
            UseNextSkill();
        }
    }

    //当前角色状态是否可以释放技能
    private bool IfCanUseSkill()
    {
        if (roseStatus.RoseDeathStatus || roseStatus.XuanYunStatus || roseStatus.FanGunStatus)
        {
            return false;
        }

        //正在吟唱、播放技能动作或玩家正在手动选择施法区域
        if (roseStatus.RoseSingStatus || roseStatus.SkillAnimationStatus || roseStatus.SkillStatus)
        {
            return false;
        }

        //玩家正在拖拽技能,或当前地图不能使用技能
        if (Game_PublicClassVar.Get_game_PositionVar.SkillMoveStatus || Application.loadedLevelName == "100001")
        {
            return false;
        }

        //目标进入攻击范围后才释放,避免在跑向怪物的途中放空
        if (!roseStatus.IfActTargetInRange())
        {
            return false;
        }

        //目标已死亡或正在脱离战斗
        AI_Property aiProperty = roseStatus.Obj_ActTarget.GetComponent<AI_Property>();
        AI_1 ai = roseStatus.Obj_ActTarget.GetComponent<AI_1>();
        return aiProperty != null && aiProperty.AI_Hp > 0 && ai != null && ai.AI_Status != "4";
    }

    //从上次释放的位置往后找到第一个可以释放的技能
    private void UseNextSkill()
    {
        List<int> orderList = Rose_GuaJiSetting.LoadSkillOrder();
        orderList.RemoveAll(space => space == -1);
        for (int i = 0; i < orderList.Count; i++)
        {
            int index = (orderIndex + i) % orderList.Count;
            MainUI_SkillGrid grid = GetSkillGrid(orderList[index]);
            if (grid == null || !IfGridCanUse(grid))
            {
                continue;
            }

            orderIndex = (index + 1) % orderList.Count;

            //等同于玩家点击技能按钮
            grid.cleckbutton();
            if (grid.GetComponent<RoseSkill_Sing_1>().IfSkillSelect)
            {
                selectGrid = grid;
                selectTimeSum = 0;
            }
            return;
        }
    }

    private MainUI_SkillGrid GetSkillGrid(int space)
    {
        Transform gridTra = Game_PublicClassVar.Get_game_PositionVar.OBJ_UI_Set.GetComponent<UI_Set>().Obj_RoseSkillSet.transform.Find("UI_MainRoseSkill_" + space);
        return gridTra != null ? gridTra.GetComponent<MainUI_SkillGrid>() : null;
    }

    //技能是否可以释放(提前过滤,避免挂机时一直弹出冷却或能量不足的提示)
    private bool IfGridCanUse(MainUI_SkillGrid grid)
    {
        string skillID = grid.SkillID;
        if (string.IsNullOrEmpty(skillID) || !skillID.StartsWith("6"))
        {
            return false;
        }

        if (grid.skillCDStatus || grid.skillCDSelfStatus)
        {
            return false;
        }

        //技能正在释放,或者是运行中的技能(再次点击会取消)
        RoseSkill_Sing_1 skillSing = grid.GetComponent<RoseSkill_Sing_1>();
        if (skillSing.IfUseSkillNow || skillSing.IfSkillRunningNow)
        {
            return false;
        }

        Rose_Proprety rosePropety = GetComponent<Rose_Proprety>();
        if (rosePropety.Rose_LanValue < int.Parse(ReadSkill("SkillUseMP", skillID)))
        {
            return false;
        }

        //战斗中不能释放的技能
        if (roseStatus.RoseFightStatus && ReadSkill("IfFightOpen", skillID) == "1")
        {
            return false;
        }

        //消耗生命值的技能
        if (ReadSkill("GameObjectName", skillID) == nameof(RoseSkill_BaoFa))
        {
            float cost = float.Parse(ReadSkill("GameObjectParameter", skillID).Split(';')[0]);
            int hp = rosePropety.Rose_Hp;
            int hpNow = rosePropety.Rose_HpNow;
            if (hpNow <= (int)(hp * cost))
            {
                return false;
            }
        }

        return true;
    }

    private string ReadSkill(string key, string skillID)
    {
        return Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData(key, "ID", skillID, "Skill_Template");
    }
}
