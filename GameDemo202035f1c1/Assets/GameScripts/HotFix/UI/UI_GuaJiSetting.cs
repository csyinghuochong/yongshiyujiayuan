using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_GuaJiSetting : MonoBehaviour
{

    public GameObject Obj_ShiQuType_1;
    public GameObject Obj_ShiQuType_2;

    public GameObject Obj_SellOpen;                 //自动一键出售
    public GameObject Obj_RangeOpen;                //原地挂机
    public GameObject Obj_UseItemOpen;              //自动使用药剂
    public UI_GuaJiSkillIcon[] SkillOrderList;      //技能释放顺序
    private GameObject skillSetObj;                 //编辑技能界面

    // Start is called before the first frame update
    void Start()
    {
        /*
        if (Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_1", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig") == "0")
        {
            Obj_ShiQuType_1.SetActive(true);
        }
        else {
            Obj_ShiQuType_1.SetActive(true);
        }

        if (Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_2", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig") == "0")
        {
            Obj_ShiQuType_2.SetActive(true);
        }
        else
        {
            Obj_ShiQuType_2.SetActive(true);
        }
        */
        updateSettingShow();
        updateOpenShow();
        updateSkillOrderShow();
    }

    //点击拾取按钮
    public void Btn_ShiQuType(string type) {

        if (type == "1") {

            if (Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_1", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig") == "0")
            {
                Game_PublicClassVar.Get_function_DataSet.DataSet_WriteData("ShiQuType_1", "1","ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig");
                //Obj_ShiQuType_1.SetActive(false);
            }
            else
            {
                Game_PublicClassVar.Get_function_DataSet.DataSet_WriteData("ShiQuType_1", "0","ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig");
                //Obj_ShiQuType_1.SetActive(true);
            }

        }

        if (type == "2")
        {
            if (Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_2", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig") == "0")
            {
                Game_PublicClassVar.Get_function_DataSet.DataSet_WriteData("ShiQuType_2", "1", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig");
                //Obj_ShiQuType_2.SetActive(false);
            }
            else
            {
                Game_PublicClassVar.Get_function_DataSet.DataSet_WriteData("ShiQuType_2", "0", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig");
                //Obj_ShiQuType_2.SetActive(true);
            }
        }

        Game_PublicClassVar.Get_function_DataSet.DataSet_SetXml("RoseConfig");

        //更新显示
        updateSettingShow();

    }

    //更新显示
    private void updateSettingShow()
    {
        Game_PublicClassVar.Get_game_PositionVar.GuaJiShiQuType_1 = Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_1", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig");
        Game_PublicClassVar.Get_game_PositionVar.GuaJiShiQuType_2 = Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_2", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig");

        if (Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_1", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig") == "0")
        {
            Obj_ShiQuType_1.SetActive(true);
        }
        else
        {
            Obj_ShiQuType_1.SetActive(false);
        }

        if (Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("ShiQuType_2", "ID", Game_PublicClassVar.Get_wwwSet.RoseID, "RoseConfig") == "0")
        {
            Obj_ShiQuType_2.SetActive(true);
        }
        else
        {
            Obj_ShiQuType_2.SetActive(false);
        }

    }

    //自动一键出售
    public void Btn_Sell()
    {
        Rose_GuaJiSetting.IfSell = !Rose_GuaJiSetting.IfSell;
        updateOpenShow();
    }

    //原地挂机
    public void Btn_Range()
    {
        Rose_GuaJiSetting.IfRange = !Rose_GuaJiSetting.IfRange;
        updateOpenShow();
    }

    //自动使用药剂
    public void Btn_UseItem()
    {
        Rose_GuaJiSetting.IfUseItem = !Rose_GuaJiSetting.IfUseItem;
        updateOpenShow();
    }

    private void updateOpenShow()
    {
        Obj_SellOpen.SetActive(Rose_GuaJiSetting.IfSell);
        Obj_RangeOpen.SetActive(Rose_GuaJiSetting.IfRange);
        Obj_UseItemOpen.SetActive(Rose_GuaJiSetting.IfUseItem);
    }

    //打开编辑技能界面
    public void Btn_EditSkill()
    {
        if (skillSetObj != null)
        {
            return;
        }

        skillSetObj = Instantiate(ResourcesManager.Instance.LoadUGUISync<GameObject>("UISet/Other/UI_GuaJiSkillSet"), Game_PublicClassVar.Get_game_PositionVar.OBJ_UI_Set.transform);
        skillSetObj.GetComponent<UI_GuaJiSkillSet>().CloseAction = updateSkillOrderShow;
    }

    //更新技能释放顺序显示
    private void updateSkillOrderShow()
    {
        List<int> orderList = Rose_GuaJiSetting.LoadSkillOrder();
        for (int i = 0; i < SkillOrderList.Length; i++)
        {
            SkillOrderList[i].ShowSkill(Rose_GuaJiSetting.GetSpaceSkillID(orderList[i]));
        }
    }

    //关闭设置时,一起关闭编辑技能界面
    void OnDestroy()
    {
        if (skillSetObj != null)
        {
            Destroy(skillSetObj);
        }
    }
}
