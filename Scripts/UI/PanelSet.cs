using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelSet : BasePanel
{
    SetData setData;
    Toggle toggle_Left;
    Toggle toggle_Right;

    Slider slider_AimMoveSpeed;
    TMP_Text text_AimNum;
    Slider slider_RunMoveSpeed;
    TMP_Text text_RunNum;
    Slider slider_Music;
    TMP_Text text_MusicNum;
    Slider slider_Sound;
    TMP_Text text_SoundNum;

    Body body;
    private void Start()
    {
        setData=BinaryDataMgr.Instance.setData;
        toggle_Left = GetControl<Toggle>("Toggle_Left");
        toggle_Right = GetControl<Toggle>("Toggle_Right");
        slider_AimMoveSpeed = GetControl<Slider>("Slider_AimMoveSpeed");
        slider_RunMoveSpeed = GetControl<Slider>("Slider_RunMoveSpeed");
        slider_Music = GetControl<Slider>("Slider_Music");
        slider_Sound = GetControl<Slider>("Slider_Sound");
        text_AimNum = GetControl<TMP_Text>("Text_AimNum");
        text_RunNum = GetControl<TMP_Text>("Text_RunNum");
        text_MusicNum = GetControl<TMP_Text>("Text_MusicNum");
        text_SoundNum = GetControl<TMP_Text>("Text_SoundNum");
        body=SceneMgr.Instance.player.GetComponentInChildren<Body>();
        
        toggle_Left.isOn=setData.leftOrRight;
        slider_AimMoveSpeed.value = setData.aimRotateSpeed / 70f;
        text_AimNum.text = ((int)(slider_AimMoveSpeed.value * 100)).ToString();
        slider_RunMoveSpeed.value = setData.moveRotateSpeed / 140f;
        text_RunNum.text=((int)(slider_RunMoveSpeed.value *100)).ToString();
        slider_Music.value=setData.bkVolume;
        text_MusicNum.text=((int)(slider_Music.value *100)).ToString();
        slider_Sound.value=setData.soundVolume;
        text_SoundNum.text= ((int)(slider_Sound.value *100)).ToString();
    }

    protected override void ToggleOnValueChanged(string toggleName, bool value)
    {
        base.ToggleOnValueChanged(toggleName, value);
        switch (toggleName)
        {
            case "Toggle_Left":
                BinaryDataMgr.Instance.setData.leftOrRight=true;
                break;
            case "Toggle_Right":
                BinaryDataMgr.Instance.setData.leftOrRight = false ;
                break;
        }
        body.UpdateSetData();
    }
    protected override void SliderOnValueChanged(string sliderName, float value)
    {
        base.SliderOnValueChanged(sliderName, value);
        switch(sliderName)
        {
            case "Slider_AimMoveSpeed":
                BinaryDataMgr.Instance.setData.aimRotateSpeed =(int) (70 * value);
                text_AimNum.text = ((int)(value * 100)).ToString();
                body.UpdateSetData();
                break;
            case "Slider_RunMoveSpeed":
                BinaryDataMgr.Instance.setData.moveRotateSpeed = (int)(140 * value);
                text_RunNum.text = ((int)(value * 100)).ToString();
                body.UpdateSetData();
                break;
            case "Slider_Music":
                BinaryDataMgr.Instance.setData.bkVolume=value;
                text_MusicNum.text= ((int)(value * 100)).ToString();
                SceneMgr.Instance.ChangeBKVolume();
                break;
            case "Slider_Sound":
                BinaryDataMgr.Instance.setData.soundVolume = value;
                text_SoundNum.text = ((int)(value * 100)).ToString();
                break;
        }
    }
    protected override void OnClick(string btnName)
    {
        base.OnClick(btnName);
        switch(btnName)
        {
            case "Button_Confirm":
                BinaryDataMgr.Instance.Save(BinaryDataMgr.Instance.setData,"SetData");
                UIManager.Instance.HidePanel("PanelSet");
                if(WaveMgr.Instance.isWaveActive)
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                }
                break;
            case "Button_OI":
                UIManager.Instance.ShowPanel<PanelTip>("PanelTip", (panelTip) =>
                {
                    Text text_Title = panelTip.GetControl<Text>("Text_Title");
                    Text text_Content = panelTip.GetControl<Text>("Text_Content");
                    text_Title.text = "²Ù×÷ËµÃ÷";
                    text_Content.text = "WASD ÒÆ¶¯\r\nÊó±ê×ó¼ü¹¥»÷£¬ÓÒ¼üÃé×¼";
                });
                break;
        }
    }
}
