using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//挂机技能格子
public class UI_GuaJiSkillIcon : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int Index;                               //第几个格子(从1开始)
    public bool IfOrder;                            //true为释放顺序格子,false为快捷技能栏格子
    public GameObject Obj_SkillIconSet;             //有技能时显示
    public GameObject Obj_SkillIcon;

    [HideInInspector]
    public UI_GuaJiSkillSet SkillSet;               //所属的编辑界面,仅用于展示时为空
    private string showSkillID;

    public bool IfHaveSkill
    {
        get { return !string.IsNullOrEmpty(showSkillID); }
    }

    public Sprite SkillIcon
    {
        get { return Obj_SkillIcon.GetComponent<Image>().sprite; }
    }

    //显示技能,ID为空时显示空格子
    public void ShowSkill(string skillID)
    {
        if (IfHaveSkill && showSkillID == skillID)
        {
            return;
        }

        showSkillID = skillID;
        Obj_SkillIconSet.SetActive(IfHaveSkill);
        if (IfHaveSkill)
        {
            string skillIconID = Game_PublicClassVar.Get_function_DataSet.DataSet_ReadData("SkillIcon", "ID", skillID, "Skill_Template");
            Obj_SkillIcon.GetComponent<Image>().sprite = ResourcesManager.Instance.LoadIconSync<Sprite>("SkillIcon/" + skillIconID);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (SkillSet != null && IfHaveSkill && !IfOrder && !eventData.dragging)
        {
            SkillSet.ClickSkill(Index);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (SkillSet != null && IfHaveSkill)
        {
            SkillSet.BeginDragSkill(this, eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (SkillSet != null)
        {
            SkillSet.DragSkill(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (SkillSet != null)
        {
            SkillSet.EndDragSkill(eventData);
        }
    }
}
