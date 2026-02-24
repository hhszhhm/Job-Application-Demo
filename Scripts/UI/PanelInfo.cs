using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelInfo : BasePanel
{
    TMP_Text tmp_text;
    public int itemID;
    //武器
    Dictionary<int, WeaponInfo> weaponData;
    //道具
    PropInfoContainer propInfoContainer;
    //一层克隆
    PlayerInfo playerinfo;
    //二层克隆
    public PlayerInfo playerInfoClone;
    string tip;
    int strIndex;

    //鼠标移动面板跟随相关数据
    public Vector2 offset = new Vector2(150, -150);
    public float screenBorderPadding = 10f;
    private Canvas canvas;
    RectTransform imageRectTransform;
    Vector2 mousePosition;
    Vector2 panelInfoSize;
    Vector2 desiredPosition;
    Vector2 localPoint;
    private void OnEnable()
    {
        tmp_text=GetControl<TMP_Text>("Text");
        weaponData= BinaryDataMgr.Instance.GetTable<WeaponInfoContainer>().dataDic;
        playerinfo = BinaryDataMgr.Instance.playerInfoClone;
        canvas = UIManager.Instance.canvas.GetComponent<Canvas>();
        imageRectTransform = GetControl<Image>("Image").transform as RectTransform;
        propInfoContainer = BinaryDataMgr.Instance.propInfoContainer;
    }
    private void Start()
    {
        ShowInfo(itemID);
    }
    

    void ShowInfo(int itemID)
    {
        //武器类0-20
        if (itemID > 0 && itemID <= 20)
        {
            tip = weaponData[itemID].tip;
            strIndex = tip.IndexOf("攻击速度");
            if (strIndex != -1)
            {
                tip = tip.Insert(strIndex + 4, "\n      ").Insert(strIndex + 4, "<sprite name=atkSpeed>")
                  .Insert(strIndex - 4, "<color=#00FF00>");
                tip = tip.Insert(tip.IndexOf("攻击速度"), "</color>");
            }
            strIndex = tip.IndexOf("暴击率");
            if (strIndex != -1)
            {
                tip = tip.Insert(strIndex + 3, "<sprite name=critical>")
                  .Insert(strIndex - 4, "<color=#00FF00>");
                tip = tip.Insert(tip.IndexOf("暴击率"), "</color>");
            }
            strIndex = tip.IndexOf("吸取概率");
            if (strIndex != -1)
            {
                tip = tip.Insert(strIndex + 4, "<sprite name=absorbProbability>")
                  .Insert(strIndex - 4, "<color=#00FF00>");
                tip = tip.Insert(tip.IndexOf("吸取概率"), "</color>");
            }
            strIndex = tip.IndexOf("金币加成");
            if (strIndex != -1)
            {
                tip = tip.Insert(strIndex + 4, "<sprite name=coin>")
                 .Insert(strIndex - 4, "<color=#00FF00>");
                tip = tip.Insert(tip.IndexOf("金币加成"), "</color>");
            }
            tmp_text.text = string.Format("<color=#FF4A00>名字：</color>{0}\n" +
                                        "<color=#FF4A00>伤害：</color>{1}\n" +
                                        "<color=#FF4A00>暴击率：</color>{2}\n" +
                                        "<color=#FF4A00>攻击速度：</color>{3}\n" +
                                        "<color=#FF4A00>吸取概率%：</color>{4}\n" +
                                        "<color=#FFD700>附加：</color>" + tip,
                                        weaponData[itemID].weaponName,
                                        weaponData[itemID].atk * (1 + (float)playerinfo.atk / 100),
                                        weaponData[itemID].critical + playerinfo.critical,
                                        (weaponData[itemID].atkSpeed * (1 + playerinfo.atkSpeed / 100)).ToString("F2"),
                                        weaponData[itemID].absorb + playerinfo.absorbProbability
                                        );
        }
        //属性类31-50
        if (itemID > 30 && itemID <= 50)
        {
            if (itemID == 31)
                tmp_text.text = string.Format("可承受的伤害为<color=#00FF00>{0}</color>", playerInfoClone.hp);
            if (itemID == 32)
                tmp_text.text = string.Format("造成伤害有<color=#00FF00>{0}%</color>概率吸取生命值", playerInfoClone.absorbProbability);
            if (itemID == 33)
                tmp_text.text = string.Format("造成伤害的<color=#00FF00>{0}%</color>可能转化为生命值", playerInfoClone.absorbStrength);
            if (itemID == 34)
                tmp_text.text = string.Format("攻击伤害为<color=#00FF00>{0}</color>", playerInfoClone.atk);
            if (itemID == 35)
                tmp_text.text = string.Format("受到伤害减免<color=#00FF00>{0}%</color>", Mathf.CeilToInt(playerInfoClone.def * 100 / (playerInfoClone.def + 20)));
            if (itemID == 36)
                tmp_text.text = string.Format("移动速度为<color=#00FF00>{0}</color>", playerInfoClone.moveSpeed);
            if (itemID == 37)
                tmp_text.text = string.Format("攻击速度为<color=#00FF00>{0}</color>", playerInfoClone.atkSpeed);
            if (itemID == 38)
                tmp_text.text = string.Format("暴击率为<color=#00FF00>{0}%</color>,暴击百分比为<color=#00FF00>{1}</color>", playerInfoClone.critical,playerInfoClone.criticalPercent);
            if (itemID == 39)
                tmp_text.text = string.Format("每杀死一只敌人可多获得<color=#00FF00>{0}</color>个金币", playerInfoClone.coin);
            if (itemID == 40)
                tmp_text.text = string.Format("击中敌人可击退<color=#00FF00>{0}</color>距离", playerInfoClone.repel);
            if (itemID == 41)
                tmp_text.text = string.Format("攻击范围为<color=#00FF00>{0}</color>", playerInfoClone.range);
            if (itemID == 42)
                tmp_text.text = string.Format("枪械可在其弹道上多击中<color=#00FF00>{0}</color>个敌人", playerInfoClone.pierce);
            if (itemID == 43)
                tmp_text.text = string.Format("后续穿透伤害是第一个命中的<color=#00FF00>{0}%</color>", playerInfoClone.pierceDamage);
            if (itemID == 44)
                tmp_text.text = string.Format("攻击附带<color=#00FF00>{0}</color>特效伤害", playerInfoClone.specialDamage);
            if (itemID == 45)
                tmp_text.text = string.Format("成长Buff标准加成为<color=#00FF00>{0}</color>", playerInfoClone.growth);
            if (itemID == 46)
                tmp_text.text = string.Format("对立面有<color=#00FF00>{0}%</color>概率是完美道具并提升高品质道具出现概率", playerInfoClone.lucky+50);
        }
        //道具类51-164
        //1-200基本道具，200-400未知好道具，400-600未知坏，600-800已知好，800-1000已知坏
        if (itemID > 50 && itemID < 200)
        {
            List<(string, float)> results = ExpandMethod.GetPropAttribute(itemID);
            tmp_text.text = $"名称：{propInfoContainer.dataDic[itemID].name}\n";
            if (propInfoContainer.dataDic[itemID].isOnlyOne)
            {
                tmp_text.text += "<color=#FF00FF>唯一</color>\n";
            }
            tmp_text.text += $"价格：{propInfoContainer.dataDic[itemID].price}\n" 
                             + $"<color=green>{GetPropAttribute(results[0].Item1)}{results[0].Item2}</color>\n"
                             + $"<color=red>{ GetPropAttribute(results[1].Item1)}{results[1].Item2}</color>";
            if (!string.IsNullOrEmpty(propInfoContainer.dataDic[itemID].tip))
            {
                tmp_text.text += $"\n<color=#FFD700>附加：{propInfoContainer.dataDic[itemID].tip}</color>";
            }
        }
        if (itemID > 200 && itemID < 600)
        {
            tmp_text.text = "<sprite name=why1>未知，可能是对立面的完美状态\n或毁坏状态";
        }
        if (itemID > 600 && itemID < 800)
        {
            List<(string, float)> results = ExpandMethod.GetPropAttribute(itemID-600);
            tmp_text.text = $"名称：{propInfoContainer.dataDic[itemID - 600].name}\n";
            if (propInfoContainer.dataDic[itemID-600].isOnlyOne)
            {
                tmp_text.text += "<color=#FF00FF>唯一</color>\n";
            }
            tmp_text.text += $"价格：{propInfoContainer.dataDic[itemID-600].price}\n"
                             + $"<color=green>{GetPropAttribute(results[0].Item1)}{results[0].Item2}</color>\n"
                             + $"<color=#999999>{GetPropAttribute(results[1].Item1)}{results[1].Item2}</color>\n";
            if (!string.IsNullOrEmpty(propInfoContainer.dataDic[itemID-600].tip))
            {
                tmp_text.text += $"<color=#FFD700>附加：{propInfoContainer.dataDic[itemID - 600].tip}</color>";
            }
        }
        if (itemID > 800 && itemID < 1000)
        {
            List<(string, float)> results = ExpandMethod.GetPropAttribute(itemID - 800);
            tmp_text.text = $"名称：{propInfoContainer.dataDic[itemID - 800].name}\n";
            if (propInfoContainer.dataDic[itemID-800].isOnlyOne)
            {
                tmp_text.text += "<color=#FF00FF>唯一</color>\n";
            }
            tmp_text.text += $"价格：{propInfoContainer.dataDic[itemID-800].price}\n"
                             + $"<color=#999999>{GetPropAttribute(results[0].Item1)}{results[0].Item2}</color>\n"
                             + $"<color=red>{GetPropAttribute(results[1].Item1)}{results[1].Item2}</color>\n";
            if (!string.IsNullOrEmpty(propInfoContainer.dataDic[itemID - 800].tip))
            {
                tmp_text.text += $"<color=#FFD700>附加：{propInfoContainer.dataDic[itemID - 800].tip}</color>";
            }
        }
    }
    string GetPropAttribute(string field)
    {
        switch (field)
        {
            case "hp":
                return "<sprite name=hp>生命值：";
            case "atk":
                return "<sprite name=atk>基础伤害%：";
            case "def":
                return "<sprite name=def>防御：";
            case "moveSpeed":
                return "<sprite name=moveSpeed>基础移速%：";
            case "critical":
                return "<sprite name=critical>暴击率：";
            case "atkSpeed":
                return "<sprite name=atkSpeed>基础攻速%：";
            case "absorbProbability":
                return "<sprite name=absorbProbability>吸取概率：";
            case "absorbStrength":
                return "<sprite name=absorbStrength>吸取强度：";
            case "coin":
                return "<sprite name=coin>金币加成：";
            case "repel":
                return "<sprite name=repel>击退：";
            case "range":
                return "<sprite name=range>基础攻击范围%：";
            case "pierce":
                return "<sprite name=pierce>穿透：";
            case "pierceDamage":
                return "<sprite name=pierceDamage>穿透伤害：";
            case "specialDamage":
                return "<sprite name=specialDamage>特殊伤害：";
            case "growth":
                return "<sprite name=growth>成长值：";
            case "lucky":
                return "<sprite name=lucky>幸运：";
        }
        return null;
    }
    private void Update()
    {
        UpdatePanelInfoPosition();
    }
    /// <summary>
    /// 面板跟随鼠标移动
    /// </summary>
    private void UpdatePanelInfoPosition()
    {
        mousePosition = Input.mousePosition;
        //panelInfoSize = imageRectTransform.sizeDelta * canvas.scaleFactor;

        // 计算默认位置
        desiredPosition = mousePosition + offset;
        //// 检查右边界
        //if (desiredPosition.x + panelInfoSize.x > Screen.width)
        //{
        //    desiredPosition.x = mousePosition.x - panelInfoSize.x - offset.x;
        //}

        //// 检查下边界
        //if (desiredPosition.y - panelInfoSize.y < 0)
        //{
        //    desiredPosition.y = mousePosition.y + panelInfoSize.y + offset.y;
        //}

        //// 确保不会超出左边界和上边界
        //desiredPosition.x = Mathf.Max(screenBorderPadding, desiredPosition.x);
        //desiredPosition.y = Mathf.Min(Screen.height - screenBorderPadding, desiredPosition.y);

        // 转换坐标
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform as RectTransform,
            desiredPosition,
            UIManager.Instance.UICamera,
            out localPoint);

        imageRectTransform.localPosition = localPoint;
    }
}
