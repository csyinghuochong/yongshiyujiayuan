using UnityEngine;

//主界面挂机显示:挂机中提示和停止按钮
public class UI_GuaJiShow : MonoBehaviour
{
    public GameObject Obj_GuaJiSet;                 //挂机中提示

    void Awake()
    {
        Obj_GuaJiSet.SetActive(false);
    }

    void Update()
    {
        GameObject roseObj = Game_PublicClassVar.Get_game_PositionVar.Obj_Rose;
        if (roseObj == null)
        {
            return;
        }

        Rose_Status roseStatus = roseObj.GetComponent<Rose_Status>();
        if (Obj_GuaJiSet.activeSelf != roseStatus.AutomaticGuaJiStatus)
        {
            Obj_GuaJiSet.SetActive(roseStatus.AutomaticGuaJiStatus);
        }
    }

    public void Btn_StopGuaJi()
    {
        Game_PublicClassVar.Get_game_PositionVar.Obj_UI_FunctionOpen.GetComponent<UI_FunctionOpen>().StopGuaJi();
    }
}
