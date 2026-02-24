using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelWin : BasePanel
{
    protected override void OnClick(string btnName)
    {
        base.OnClick(btnName);
        switch (btnName)
        {
            case "Button_Endless":
                SceneMgr.Instance.PropScene();
                break;
            case "Button_BeginPanel":
                SceneMgr.Instance.NewGame();
                break;
        }
    }
}
