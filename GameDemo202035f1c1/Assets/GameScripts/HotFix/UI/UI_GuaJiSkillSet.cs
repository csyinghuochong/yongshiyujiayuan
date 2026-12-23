using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//编辑挂机技能界面:左侧为快捷技能栏,右侧为挂机释放顺序
public class UI_GuaJiSkillSet : MonoBehaviour
{
    public UI_GuaJiSkillIcon[] SkillSpaceList;      //快捷技能栏
    public UI_GuaJiSkillIcon[] SkillOrderList;      //挂机释放顺序
    public GameObject Obj_DragIcon;                 //拖拽时跟随手指的图标

    public Action CloseAction;                      //关闭界面时执行

    private List<int> orderList;
    private UI_GuaJiSkillIcon dragIcon;             //正在拖拽的格子

    void Awake()
    {
        orderList = Rose_GuaJiSetting.LoadSkillOrder();
        Obj_DragIcon.SetActive(false);

        foreach (UI_GuaJiSkillIcon icon in SkillSpaceList)
        {
            icon.SkillSet = this;
            icon.ShowSkill(Rose_GuaJiSetting.GetSpaceSkillID(icon.Index));
        }

        foreach (UI_GuaJiSkillIcon icon in SkillOrderList)
        {
            icon.SkillSet = this;
        }
        updateOrderShow();
    }

    private void updateOrderShow()
    {
        for (int i = 0; i < SkillOrderList.Length; i++)
        {
            SkillOrderList[i].ShowSkill(Rose_GuaJiSetting.GetSpaceSkillID(orderList[i]));
        }
    }

    //点击快捷技能栏内的技能,放到第一个空位
    public void ClickSkill(int space)
    {
        if (orderList.Contains(space))
        {
            Game_PublicClassVar.Get_function_UI.GameGirdHint_Front("已放置该技能!");
            return;
        }

        //技能栏内已经移除的技能视为空位
        int index = orderList.FindIndex(orderSpace => Rose_GuaJiSetting.GetSpaceSkillID(orderSpace) == "");
        if (index >= 0)
        {
            orderList[index] = space;
            updateOrderShow();
        }
    }

    public void BeginDragSkill(UI_GuaJiSkillIcon icon, PointerEventData eventData)
    {
        dragIcon = icon;
        Obj_DragIcon.SetActive(true);
        Obj_DragIcon.transform.SetAsLastSibling();
        Obj_DragIcon.transform.Find("Img_SkillIcon").GetComponent<Image>().sprite = icon.SkillIcon;
        DragSkill(eventData);
    }

    public void DragSkill(PointerEventData eventData)
    {
        if (dragIcon == null)
        {
            return;
        }

        Vector2 posi;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, eventData.position, eventData.pressEventCamera, out posi))
        {
            Obj_DragIcon.transform.localPosition = new Vector3(posi.x, posi.y, 0);
        }
    }

    public void EndDragSkill(PointerEventData eventData)
    {
        if (dragIcon == null)
        {
            return;
        }

        UI_GuaJiSkillIcon startIcon = dragIcon;
        dragIcon = null;
        Obj_DragIcon.SetActive(false);

        //只能放到释放顺序的格子上
        GameObject endObj = eventData.pointerCurrentRaycast.gameObject;
        UI_GuaJiSkillIcon endIcon = endObj != null ? endObj.GetComponentInParent<UI_GuaJiSkillIcon>() : null;
        if (endIcon == null || !endIcon.IfOrder)
        {
            return;
        }

        int endIndex = endIcon.Index - 1;
        if (startIcon.IfOrder)
        {
            //交换两个位置
            int startIndex = startIcon.Index - 1;
            int space = orderList[startIndex];
            orderList[startIndex] = orderList[endIndex];
            orderList[endIndex] = space;
        }
        else
        {
            //放到指定位置,已经放置过的从原位置移除
            int oldIndex = orderList.IndexOf(startIcon.Index);
            if (oldIndex >= 0)
            {
                orderList[oldIndex] = -1;
            }
            orderList[endIndex] = startIcon.Index;
        }
        updateOrderShow();
    }

    //清空顺序
    public void Btn_Reset()
    {
        for (int i = 0; i < orderList.Count; i++)
        {
            orderList[i] = -1;
        }
        updateOrderShow();
    }

    //关闭界面时保存
    public void Btn_CloseUI()
    {
        Rose_GuaJiSetting.SaveSkillOrder(orderList);
        if (CloseAction != null)
        {
            CloseAction();
        }
        Destroy(this.gameObject);
    }
}
