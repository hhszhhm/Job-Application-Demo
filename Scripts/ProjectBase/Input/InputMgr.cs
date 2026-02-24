using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

/// <summary>
/// 1.Input类
/// 2.事件中心模块
/// 3.公共Mono模块的使用
/// </summary>
public class InputMgr : BaseManager<InputMgr>
{

    private bool isStart = false;
    /// <summary>
    /// 构造函数中 添加Updata监听
    /// </summary>
    public InputMgr()
    {
        MonoMgr.Instance.AddUpdateListener(MyUpdate);
    }

    /// <summary>
    /// 是否开启或关闭 我的输入检测
    /// </summary>
    public void StartOrEndCheck(bool isOpen)
    {
        isStart = isOpen;
    }

    /// <summary>
    /// 用来检测按键抬起按下 分发事件的
    /// </summary>
    /// <param name="key"></param>
    private void CheckEscCode()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PanelSet panelSet = UIManager.Instance.GetPanel<PanelSet>("PanelSet");
            if (panelSet != null)
            {
                BinaryDataMgr.Instance.Save(BinaryDataMgr.Instance.setData, "SetData");
                UIManager.Instance.HidePanel("PanelSet");
                if (WaveMgr.Instance.isWaveActive)
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }
            else
            {
                UIManager.Instance.ShowPanel<PanelSet>("PanelSet");
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }
    }
    private void CheckKeyCode(KeyCode key)
    {
        //事件中心模块 分发按下抬起事件
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S)
            || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
        {
            float[] v = new float[2] { Input.GetAxisRaw("Vertical"), Input.GetAxisRaw("Horizontal") };
            EventCenter.Instance.EventTrigger("移动", v);
        }
        //if (Input.GetAxis("Mouse X") != 0)
        //    EventCenter.Instance.EventTrigger("视角左右", Input.GetAxis("Mouse X"));
        if (Input.GetAxis("Mouse Y") != 0|| Input.GetAxis("Mouse X") != 0)
        {
            float[] v = new float[2] { Input.GetAxisRaw("Mouse X"), Input.GetAxis("Mouse Y") };
            EventCenter.Instance.EventTrigger("视角", v);
        }
            
        //if (!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
        //    EventCenter.Instance.EventTrigger("未移动");
        if (Input.GetMouseButton(1) || Input.GetMouseButtonUp(1))
        {
            bool v = Input.GetMouseButton(1);
            EventCenter.Instance.EventTrigger("瞄准", v);

            if (v == false)
            {
                EventCenter.Instance.EventTrigger("攻击", false);
            }
            else if(Input.GetMouseButtonDown(0) || Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
            {
                bool value = Input.GetMouseButton(0);
                EventCenter.Instance.EventTrigger("攻击", value);
            }
        }
        
    }

    private void MyUpdate()
    {
        //没有开启输入检测 就不去检测 直接return
        if (!isStart)
            return;
        CheckEscCode();
        CheckKeyCode(KeyCode.W);
        CheckKeyCode(KeyCode.S);
        CheckKeyCode(KeyCode.A);
        CheckKeyCode(KeyCode.D);
    }
	
}
