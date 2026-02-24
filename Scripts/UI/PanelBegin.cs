using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PanelBegin : BasePanel
{
    private void Start()
    {
        CustomButtonEvent();
    }
    /// <summary>
    /// 按钮鼠标进入事件
    /// </summary>
    void CustomButtonEvent()
    {
        UnityAction<BaseEventData> callback = MyCallback;
        foreach (var btn in controlDic.ToList())
        {
            for (int i = 0; i < controlDic[btn.Key].Count; ++i)
            {
                if (controlDic[btn.Key][i] is Button)
                    UIManager.AddCustomEventListener(controlDic[btn.Key][i], EventTriggerType.PointerEnter, callback);
            }
        }
    }
    void MyCallback(BaseEventData eventData)
    {
        (eventData as PointerEventData).pointerEnter.transform.DOShakeRotation(duration: 0.5f,strength: 10f,vibrato: 5);
    }
    /// <summary>
    /// 为按钮添加事件
    /// </summary>
    /// <param name="btnName"></param>
    protected override void OnClick(string btnName)
    {
        base.OnClick(btnName);
        switch (btnName)
        {
            case "Button_Begin":
                UIManager.Instance.ShowPanel<PanelWeaponChoose>("PanelWeaponChoose");
                break;
            case "Button_Set":
                UIManager.Instance.ShowPanel<PanelSet>("PanelSet");
                break;
            case "Button_Achievement":
                break;
            case "Button_Quit":
                Application.Quit();
                break;
            case "Button_About":
                UIManager.Instance.ShowPanel<PanelTip>("PanelTip", (panelTip) =>
                {
                    Text text_Title = panelTip.GetControl<Text>("Text_Title");
                    Text text_Content = panelTip.GetControl<Text>("Text_Content");
                    text_Title.text = "关于";
                    text_Content.text = "抱歉，因时间仓促未完成\n成就系统\n除步枪外其他武器\n数值平衡（已给予道具金币）";
                });
                break;
        }
    }
}
