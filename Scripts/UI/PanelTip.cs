using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelTip : BasePanel
{
    string panelName;
    private void Start()
    {
        panelName=gameObject.name;
    }
    protected override void OnClick(string btnName)
    {
        if(btnName == "Button_Confirm")
        {
            UIManager.Instance.HidePanel(panelName);
        }
    }
}
