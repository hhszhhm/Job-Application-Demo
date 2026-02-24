using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PanelWeaponChoose : BasePanel
{
    PlayerInfo playerInfo;
    Dictionary<int,WeaponInfo> weaponData;
    PlayerInfo playerInfoCloneClone;
    int attributeCount = 16;
    //鼠标进入tonggle
    int toggleIndex;
    //鼠标进入text
    int textIndex;
    //选Toggle
    int selectedIndex =1;
    //更新属性
    Text text;
    //更新玩家属性
    string tip;
    int strIndex;
    void Start()
    {
        weaponData = BinaryDataMgr.Instance.GetTable<WeaponInfoContainer>().dataDic;
        playerInfo = BinaryDataMgr.Instance.playerInfo;
        //数据单例下的一层克隆数据是游戏用的，二层面板克隆是为了显示调整，选定后赋值给数据单例下的克隆数据
        playerInfoCloneClone =BinaryDataMgr.Instance.InfoClone(BinaryDataMgr.Instance.playerInfoClone);
        CustomToggleEvent();
        CustomTextEvent();
        UpdatePlayerData();
        ShowAttribute(); 
    }
    #region 为武器Toggle添加鼠标进入事件
    void CustomToggleEvent()
    {
        UnityAction<BaseEventData> enterCallback = EnterToggleCallback;
        UnityAction<BaseEventData> exitCallback = ExitToggleCallback;
        for (int i = 0; i < weaponData.Count; i++)
        {
            Toggle nowWeapon=GetControl<Toggle>(string.Format("Toggle_Weapon00{0}", i + 1));
            UIManager.AddCustomEventListener(nowWeapon, EventTriggerType.PointerEnter, enterCallback);
            UIManager.AddCustomEventListener(nowWeapon,EventTriggerType.PointerExit, exitCallback);
        }
    }
    void EnterToggleCallback(BaseEventData eventData)
    {
        toggleIndex = (eventData as PointerEventData).pointerEnter.GetItemID<Toggle>();
        UIManager.Instance.ShowPanel<PanelInfo>("PanelInfo", (panelInfo) =>
        {
            panelInfo.itemID = toggleIndex;
        });
    }
    void ExitToggleCallback(BaseEventData eventData)
    {
        UIManager.Instance.HidePanel("PanelInfo");
    }
    #endregion
    #region 为属性文本添加鼠标进入事件
    void CustomTextEvent()
    {
        UnityAction<BaseEventData> enterCallback = EnterTextCallback;
        UnityAction<BaseEventData> exitCallback = ExitTextCallback;
        for (int i = 0;i < attributeCount; i++)
        {
            Text attributeText=GetControl<Text>(string.Format("Text_Attribute0{0}",i+31));
            UIManager.AddCustomEventListener(attributeText, EventTriggerType.PointerEnter, enterCallback);
            UIManager.AddCustomEventListener(attributeText, EventTriggerType.PointerExit, exitCallback);
        }
    }
    void EnterTextCallback(BaseEventData eventData)
    {
        textIndex = (eventData as PointerEventData).pointerEnter.GetItemID<Text>(false);
        UIManager.Instance.ShowPanel<PanelInfo>("PanelInfo", (panelInfo) =>
        {
            panelInfo.playerInfoClone = playerInfoCloneClone;
            panelInfo.itemID=textIndex;
        });
        
    }
    void ExitTextCallback(BaseEventData eventData)
    {
        UIManager.Instance.HidePanel("PanelInfo");
    }
    #endregion
    /// <summary>
    /// 选择武器Toggle
    /// </summary>
    /// <param name="toggleName"></param>
    /// <param name="value"></param>
    protected override void ToggleOnValueChanged(string toggleName, bool value)
    {
        base.ToggleOnValueChanged(toggleName, value);
        if (value)
        {
            PoolMgr.Instance.GetObj("Prefab/Sound/Button");
            playerInfoCloneClone = BinaryDataMgr.Instance.InfoClone(BinaryDataMgr.Instance.playerInfoClone);
            selectedIndex = int.Parse(toggleName.Length >= 3 ? toggleName.Substring(toggleName.Length - 3) : "");
            UpdatePlayerData();
            ShowAttribute();
        }
    }
    /// <summary>
    /// 更新玩家属性
    /// </summary>
    void UpdatePlayerData()
    {
        playerInfoCloneClone.atk += weaponData[selectedIndex].atk;
        playerInfoCloneClone.atkSpeed += weaponData[selectedIndex].atkSpeed;
        playerInfoCloneClone.critical += weaponData[selectedIndex].critical;

        tip = weaponData[selectedIndex].tip;
        strIndex = tip.IndexOf("攻击速度");
        if (strIndex!=-1)
            playerInfoCloneClone.atkSpeed *= 1+int.Parse(tip.Substring(strIndex-3, 2))/100f;
        strIndex = tip.IndexOf("暴击率");
        if (strIndex != -1)
            playerInfoCloneClone.critical += int.Parse(tip.Substring(strIndex - 3, 2));
        strIndex = tip.IndexOf("吸取概率");
        if (strIndex != -1)
            playerInfoCloneClone.absorbProbability += int.Parse(tip.Substring(strIndex - 3, 2));
        strIndex = tip.IndexOf("金币加成");
        if (strIndex != -1)
            playerInfoCloneClone.coin += int.Parse(tip.Substring(strIndex - 2, 2));

    }
    /// <summary>
    /// 更新面板属性
    /// </summary>
    void ShowAttribute()
    {
        text = GetControl<Text>("Text_Attribute031");
        if(playerInfoCloneClone.hp>playerInfo.hp)
            text.text = string.Format("生命值：<color=#00FF00>{0}</color>", playerInfoCloneClone.hp);
        else if(playerInfoCloneClone.hp<playerInfo.hp)
            text.text = string.Format("生命值：<color=#FF0000>{0}</color>", playerInfoCloneClone.hp);
        else text.text = "生命值：" + playerInfoCloneClone.hp;

        text = GetControl<Text>("Text_Attribute032");
        if (playerInfoCloneClone.absorbProbability > playerInfo.absorbProbability)
            text.text = string.Format("吸取概率%：<color=#00FF00>{0}</color>", playerInfoCloneClone.absorbProbability);
        else if (playerInfoCloneClone.absorbProbability < playerInfo.absorbProbability)
            text.text = string.Format("吸取概率%：<color=#FF0000>{0}</color>", playerInfoCloneClone.absorbProbability);
        else text.text = "吸取概率%：" + playerInfoCloneClone.absorbProbability;

        text = GetControl<Text>("Text_Attribute033");
        if (playerInfoCloneClone.absorbStrength > playerInfo.absorbStrength)
            text.text = string.Format("吸取强度%：<color=#00FF00>{0}</color>", playerInfoCloneClone.absorbStrength);
        else if (playerInfoCloneClone.absorbStrength < playerInfo.absorbStrength)
            text.text = string.Format("吸取强度%：<color=#FF0000>{0}</color>", playerInfoCloneClone.absorbStrength);
        else text.text = "吸取强度%：" + playerInfoCloneClone.absorbStrength;

        text = GetControl<Text>("Text_Attribute034");
        if (playerInfoCloneClone.atk > playerInfo.atk)
            text.text = string.Format("伤害：<color=#00FF00>{0}</color>", playerInfoCloneClone.atk);
        else if (playerInfoCloneClone.atk < playerInfo.atk)
            text.text = string.Format("伤害：<color=#FF0000>{0}</color>", playerInfoCloneClone.atk);
        else text.text = "伤害：" + playerInfoCloneClone.atk;

        text = GetControl<Text>("Text_Attribute035");
        if (playerInfoCloneClone.def > playerInfo.def)
            text.text = string.Format("防御：<color=#00FF00>{0}</color>", playerInfoCloneClone.def);
        else if (playerInfoCloneClone.def < playerInfo.def)
            text.text = string.Format("防御：<color=#FF0000>{0}</color>", playerInfoCloneClone.def);
        else text.text = "防御：" + playerInfoCloneClone.def;

        text = GetControl<Text>("Text_Attribute036");
        if (playerInfoCloneClone.moveSpeed > playerInfo.moveSpeed)
            text.text = string.Format("移动速度：<color=#00FF00>{0}</color>", playerInfoCloneClone.moveSpeed);
        else if (playerInfoCloneClone.moveSpeed < playerInfo.moveSpeed)
            text.text = string.Format("移动速度：<color=#FF0000>{0}</color>", playerInfoCloneClone.moveSpeed);
        else text.text = "移动速度：" + playerInfoCloneClone.moveSpeed;

        text = GetControl<Text>("Text_Attribute037");
        if (playerInfoCloneClone.atkSpeed > playerInfo.atkSpeed)
            text.text = string.Format("攻击速度：<color=#00FF00>{0}</color>", playerInfoCloneClone.atkSpeed);
        else if (playerInfoCloneClone.atkSpeed < playerInfo.atkSpeed)
            text.text = string.Format("攻击速度：<color=#FF0000>{0}</color>", playerInfoCloneClone.atkSpeed);
        else text.text = "攻击速度：" + playerInfoCloneClone.atkSpeed.ToString("F2");

        text = GetControl<Text>("Text_Attribute038");
        if (playerInfoCloneClone.critical > playerInfo.critical)
            text.text = string.Format("暴击率%：<color=#00FF00>{0}</color>", playerInfoCloneClone.critical);
        else if (playerInfoCloneClone.critical < playerInfo.critical)
            text.text = string.Format("暴击率%：<color=#FF0000>{0}</color>", playerInfoCloneClone.critical);
        else text.text = "暴击率%：" + playerInfoCloneClone.critical;

        text = GetControl<Text>("Text_Attribute039");
        if (playerInfoCloneClone.coin > playerInfo.coin)
            text.text = string.Format("金币加成：<color=#00FF00>{0}</color>", playerInfoCloneClone.coin);
        else if (playerInfoCloneClone.coin < playerInfo.coin)
            text.text = string.Format("金币加成：<color=#FF0000>{0}</color>", playerInfoCloneClone.coin);
        else text.text = "金币加成：" + playerInfoCloneClone.coin;

        text = GetControl<Text>("Text_Attribute040");
        if (playerInfoCloneClone.repel > playerInfo.repel)
            text.text = string.Format("击退：<color=#00FF00>{0}</color>", playerInfoCloneClone.repel);
        else if (playerInfoCloneClone.repel < playerInfo.repel)
            text.text = string.Format("击退：<color=#FF0000>{0}</color>", playerInfoCloneClone.repel);
        else text.text = "击退：" + playerInfoCloneClone.repel;

        text = GetControl<Text>("Text_Attribute041");
        if (playerInfoCloneClone.range > playerInfo.range)
            text.text = string.Format("攻击范围：<color=#00FF00>{0}</color>", playerInfoCloneClone.range);
        else if (playerInfoCloneClone.range < playerInfo.range)
            text.text = string.Format("攻击范围：<color=#FF0000>{0}</color>", playerInfoCloneClone.range);
        else text.text = "攻击范围：" + playerInfoCloneClone.range;

        text = GetControl<Text>("Text_Attribute042");
        if (playerInfoCloneClone.pierce > playerInfo.pierce)
            text.text = string.Format("穿透：<color=#00FF00>{0}</color>", playerInfoCloneClone.pierce);
        else if (playerInfoCloneClone.pierce < playerInfo.pierce)
            text.text = string.Format("穿透：<color=#FF0000>{0}</color>", playerInfoCloneClone.pierce);
        else text.text = "穿透：" + playerInfoCloneClone.pierce;

        text = GetControl<Text>("Text_Attribute043");
        if (playerInfoCloneClone.pierceDamage > playerInfo.pierceDamage)
            text.text = string.Format("穿透伤害%：<color=#00FF00>{0}</color>", playerInfoCloneClone.pierceDamage);
        else if (playerInfoCloneClone.pierceDamage < playerInfo.pierceDamage)
            text.text = string.Format("穿透伤害%：<color=#FF0000>{0}</color>", playerInfoCloneClone.pierceDamage);
        else text.text = "穿透伤害%：" + playerInfoCloneClone.pierceDamage;

        text = GetControl<Text>("Text_Attribute044");
        if (playerInfoCloneClone.specialDamage > playerInfo.specialDamage)
            text.text = string.Format("特效伤害：<color=#00FF00>{0}</color>", playerInfoCloneClone.specialDamage);
        else if (playerInfoCloneClone.specialDamage < playerInfo.specialDamage)
            text.text = string.Format("特效伤害：<color=#FF0000>{0}</color>", playerInfoCloneClone.specialDamage);
        else text.text = "特效伤害：" + playerInfoCloneClone.specialDamage;

        text = GetControl<Text>("Text_Attribute045");
        if (playerInfoCloneClone.growth > playerInfo.growth)
            text.text = string.Format("成长值：<color=#00FF00>{0}</color>", playerInfoCloneClone.growth);
        else if (playerInfoCloneClone.growth < playerInfo.growth)
            text.text = string.Format("成长值：<color=#FF0000>{0}</color>", playerInfoCloneClone.growth);
        else text.text = "成长值：" + playerInfoCloneClone.growth;

        text = GetControl<Text>("Text_Attribute046");
        if (playerInfoCloneClone.lucky > playerInfo.lucky)
            text.text = string.Format("幸运：<color=#00FF00>{0}</color>", playerInfoCloneClone.lucky);
        else if (playerInfoCloneClone.lucky < playerInfo.lucky)
            text.text = string.Format("幸运：<color=#FF0000>{0}</color>", playerInfoCloneClone.lucky);
        else text.text = "幸运：" + playerInfoCloneClone.lucky;
    }
    protected override void OnClick(string btnName)
    {
        base.OnClick(btnName);
        if (btnName == "Button_Back")
        {
            SceneMgr.Instance.BeginScene();
        }
        if (btnName == "Button_Game")
        {
            BinaryDataMgr.Instance.playerInfoClone = playerInfoCloneClone;
            BinaryDataMgr.Instance.playerInfo = BinaryDataMgr.Instance.InfoClone(playerInfoCloneClone);

            SceneMgr.Instance.GameScene();
            WaveMgr.Instance.StartNextWave();
        }
    }
}
