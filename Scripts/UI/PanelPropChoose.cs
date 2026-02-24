using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class PanelPropChoose : BasePanel
{
    Transform content;
    Button panelButton;
    Button cubeButton;
    Text text;
    int attributeCount = 16;
    //波次
    public int currentWave = 1;
    int refreshCost ;
    //道具
    PropWeightData propWeightData;
    PropInfoContainer propInfoContainerClone;
    Dictionary<int,(int,bool)> props = new Dictionary<int, (int, bool)>();//序列号,道具id和好卡还是坏卡
    Dictionary<int, (int, int)> ownProps = new Dictionary<int, (int, int)>();
    int indexCanFindOppositeRandom;
    bool alreadyFindOpposite;
    int canFindOppositeIndex = -1;
    //骰子
    GameObject cube;
    Animator cubeAnimator;
    int imageIndex;
    Vector3 cubeScale = new Vector3(2.46f, 2.46f, 2.46f);
    public float scaleNum = 1.4f;
    Quaternion quaternion;
    bool isBackRotating=false;
    //属性
    PlayerInfo playerInfoClone;
    PlayerInfo playerInfo;
    
    void Start()
    {
        cube = ResMgr.Instance.Load<GameObject>("UI/Panel/Cube");
        cubeAnimator = cube.GetComponent<Animator>();
        content = GetControl<ScrollRect>("Scroll View").content.transform;
        playerInfoClone=BinaryDataMgr.Instance.playerInfoClone;
        playerInfo = BinaryDataMgr.Instance.playerInfo;
        currentWave=WaveMgr.Instance.currentWave;
        for (int i = 1; i < 4; i++)
        {
            cube.transform.Find(i.ToString()).GetComponent<Canvas>().worldCamera=UIManager.Instance.UICamera;
        }
        propWeightData =BinaryDataMgr.Instance.propWeightData;
        propInfoContainerClone=BinaryDataMgr.Instance.propInfoContainerClone;
        ownProps =BinaryDataMgr.Instance.ownProps;
        quaternion = Quaternion.identity;
        ShowText();
        Refresh();
        CustomPropEvent();
        CustomTextEvent();
        CubeOnClick();
        UpdatePanel();
    }

    // Update is called once per frame
    void Update()
    {
        if(!isBackRotating)
            CubeRotate();
    }
    protected override void OnClick(string btnName)
    {
        base.OnClick(btnName);
        switch (btnName)
        {
            case "Button_Refresh": Refresh(); break;
            case "Button_OppositeSide004":
                StartCoroutine(BackRotateCoroutine(4));
                BuyProp(4);
                break;
            case "Button_OppositeSide005":
                StartCoroutine(BackRotateCoroutine(5));
                BuyProp(5);
                break;
            case "Button_OppositeSide006":
                StartCoroutine(BackRotateCoroutine(6));
                BuyProp(6);
                break;
            case "Button_NextWave":
                SceneMgr.Instance.GameScene();
                WaveMgr.Instance.StartNextWave();
                break;
                //游戏按钮存储背包数据逻辑
        }
    }
    //方块按钮事件
    void CubeOnClick()
    {
        for (int i = 1; i < 4; ++i)
        {
            int index = i;
            cubeButton = cube.transform.Find($"{i}/Button00{i}").GetComponent<Button>();
            cubeButton.onClick.AddListener(() =>
            {
                PoolMgr.Instance.GetObj("Prefab/Sound/Button");
                BuyProp(index);
            });
        }
    }
    void BuyProp(int index)
    {
        int cost = 0;
        int realPropID = 0;
        if (index >= 4)
        {
            Sprite sprite;
            //好道具
            if (!props[index].Item2)
            {
                realPropID = props[index].Item1 - 200;
                cost = propInfoContainerClone.dataDic[realPropID].price;
                if (playerInfoClone.ownCoins < cost)
                {
                    CoinNotEnough();
                    return;
                }
                sprite = ResMgr.Instance.Load<Sprite>($"UI/Icon/PropIcon/{realPropID}_1");
            }
            //差道具
            else
            {
                realPropID = props[index].Item1 - 400;
                cost = propInfoContainerClone.dataDic[realPropID].price;
                if (playerInfoClone.ownCoins < cost)
                {
                    CoinNotEnough();
                    return;
                }
                sprite = ResMgr.Instance.Load<Sprite>($"UI/Icon/PropIcon/{realPropID}_0");
            }
            
            Image image_Back = cube.transform.Find($"{index}/Button00{index}").GetComponent<Image>();
            image_Back.sprite = sprite;
            panelButton = GetControl<Button>($"Button_OppositeSide00{index}");
            panelButton.interactable = false;
            cubeButton = cube.transform.Find($"{index - 3}/Button00{index - 3}").GetComponent<Button>();
            cubeButton.interactable = false;
        }
        else
        {
            realPropID = props[index].Item1;
            cost = propInfoContainerClone.dataDic[realPropID].price;
            if (playerInfoClone.ownCoins < cost)
            {
                CoinNotEnough();
                return;
            }
            panelButton = GetControl<Button>($"Button_OppositeSide00{index+3}");
            panelButton.interactable = false;
            cubeButton = cube.transform.Find($"{index}/Button00{index}").GetComponent<Button>();
            cubeButton.interactable = false;
        }
        //加属性
        UpdateAttribute(props[index].Item1);
        //删唯一道具
        if (propInfoContainerClone.dataDic[realPropID].isOnlyOne == true)
        {
            propInfoContainerClone.dataDic.Remove(realPropID);
        }
        //背包加道具
        var matchedKey = ownProps.FirstOrDefault(pair => pair.Value.Item1 == props[index].Item1).Key;
        if (matchedKey != default(int))
        {
            ownProps[matchedKey] = (ownProps[matchedKey].Item1, ownProps[matchedKey].Item2 + 1);
        }
        else
        {
            ownProps.Add(ownProps.Count + 1, (props[index].Item1, 1));
        }
        playerInfoClone.ownCoins -= cost;
        UpdatePanel();
    } 
    //更新面板
    void UpdatePanel()
    {
        foreach(Transform child in content)
        {
            Destroy(child.gameObject);
        }
        Sprite sprite=null;
        for (int i=ownProps.Count; i>0; i--)
        {
            GameObject prop = ResMgr.Instance.Load<GameObject>("UI/Panel/Prop");
            if (ownProps[i].Item1>200&& ownProps[i].Item1 <400)
            {
                sprite = ResMgr.Instance.Load<Sprite>($"UI/Icon/PropIcon/{ownProps[i].Item1 - 200}_1");
                prop.name = (ownProps[i].Item1 + 400).ToString();
            }
            else if(ownProps[i].Item1 > 400 && ownProps[i].Item1 < 600)
            {
                sprite = ResMgr.Instance.Load<Sprite>($"UI/Icon/PropIcon/{ownProps[i].Item1 - 400}_0");
                prop.name = (ownProps[i].Item1 + 400).ToString();
            }
            else if(ownProps[i].Item1 < 200)
            {
                sprite = ResMgr.Instance.Load<Sprite>($"UI/Icon/PropIcon/{ownProps[i].Item1}");
                prop.name = "0"+ownProps[i].Item1.ToString();
            }
            prop.transform.SetParent(GetControl<ScrollRect>("Scroll View").content.transform, false);
            Image propImage = prop.GetComponent<Image>();
            propImage.sprite = sprite;
            Text propText = prop.GetComponentInChildren<Text>();
            propText.text = ownProps[i].Item2.ToString();
            CustomPropEvent(propImage);
            UpdateCoin();
        }
        ShowAttribute();
    }
    #region 买道具更新属性
    void UpdateAttribute(int propID)
    {
        List<(string, float)> results;
        FieldInfo playerField;
        float result;
        
        if (propID > 200 && propID < 400)
        {
            results =ExpandMethod.GetPropAttribute(propID-200);
            playerField = typeof(PlayerInfo).GetField(results[0].Item1);
            result = isAddNotMultiplication(results[0].Item1)?
                results[0].Item2 + (float)playerField.GetValue(playerInfoClone):
                (float)playerField.GetValue(playerInfo)*results[0].Item2/100f+ (float)playerField.GetValue(playerInfoClone);
            playerField.SetValue(playerInfoClone, result);
            ExtraAttribute(propID - 200);
        }
        else if (propID > 400 && propID < 600)
        {
            results = ExpandMethod.GetPropAttribute(propID - 400);
            playerField = typeof(PlayerInfo).GetField(results[1].Item1);
            result = isAddNotMultiplication(results[1].Item1) ?
                results[1].Item2 + (float)playerField.GetValue(playerInfoClone) :
                (float)playerField.GetValue(playerInfo) * results[1].Item2 / 100f + (float)playerField.GetValue(playerInfoClone);
            playerField.SetValue(playerInfoClone, result);
            ExtraAttribute(propID - 400);
        }
        else if(propID < 200)
        {
            results = ExpandMethod.GetPropAttribute(propID);
            playerField = typeof(PlayerInfo).GetField(results[0].Item1);
            result = isAddNotMultiplication(results[0].Item1) ?
                results[0].Item2 + (float)playerField.GetValue(playerInfoClone) :
                (float)playerField.GetValue(playerInfo) * results[0].Item2 / 100f + (float)playerField.GetValue(playerInfoClone);
            playerField.SetValue(playerInfoClone, result);
            playerField = typeof(PlayerInfo).GetField(results[1].Item1);
            result = isAddNotMultiplication(results[1].Item1) ?
                results[1].Item2 + (float)playerField.GetValue(playerInfoClone) :
                (float)playerField.GetValue(playerInfo) * results[1].Item2 / 100f + (float)playerField.GetValue(playerInfoClone);
            playerField.SetValue(playerInfoClone, result);
            ExtraAttribute(propID);
        }
    }
    bool isAddNotMultiplication(string value)
    {
        if(value== "atk" || value == "moveSpeed" || value == "atkSpeed" || value == "range")
            return false;
        else return true;
    }
    void ExtraAttribute(int propID)
    {
        switch (propID)
        {
            case 65:BinaryDataMgr.Instance.propEffectData.absorbStrengthAccordingtoHp = true;break;
            case 66:BinaryDataMgr.Instance.propEffectData.canAbsorbStrengthCritical = true;break;
            case 74:BinaryDataMgr.Instance.propEffectData.duringWaveAtkAdd = true;break;
            case 75:playerInfoClone.atk*=1.25f;break;
            case 83:playerInfoClone.criticalPercent+=25f;break;
            case 91: BinaryDataMgr.Instance.propEffectData.endWaveDefAdd = true; break;
            case 92: BinaryDataMgr.Instance.propEffectData.hurtReboundDefNum = true; break;
            case 100: BinaryDataMgr.Instance.propEffectData.atkWithSpeedDifferenceNum = true; break;
            case 106: playerInfoClone.hp += (playerInfoClone.hp-playerInfo.hp)*0.2f; break;
            case 108: BinaryDataMgr.Instance.propEffectData.atkWithHpNum = true; break;
            case 116: playerInfoClone.atkSpeed*=(1+playerInfoClone.absorbProbability/100f); break;
            case 124: BinaryDataMgr.Instance.propEffectData.endWaveGetCoin = true; break;
            case 140: BinaryDataMgr.Instance.propEffectData.canPierceDamageCritical = true; break;
            case 141: BinaryDataMgr.Instance.propEffectData.atkSpeedGrowth = true; break;
            case 142: BinaryDataMgr.Instance.propEffectData.rangeGrowth = true; break;
            case 143: BinaryDataMgr.Instance.propEffectData.moveSpeedGrowth = true; break;
            case 144: BinaryDataMgr.Instance.propEffectData.hpGrowth = true; break;
            case 145: BinaryDataMgr.Instance.propEffectData.specialGrowth = true; break;
            case 146: BinaryDataMgr.Instance.propEffectData.pierceDamageGrowth = true; break;
            case 147: BinaryDataMgr.Instance.propEffectData.defGrowth = true; break;
            case 148: BinaryDataMgr.Instance.propEffectData.luckyGrowth = true; break;
            case 155: BinaryDataMgr.Instance.propEffectData.canFindOppositeRandom = true; break;
            case 156: BinaryDataMgr.Instance.propEffectData.canFindOppositeFirst = true; break;
            case 157: BinaryDataMgr.Instance.propEffectData.atkWithBurning = true; break;
            case 158: BinaryDataMgr.Instance.propEffectData.atkWithIce = true; break;
            case 159: BinaryDataMgr.Instance.propEffectData.burningInterval -=0.1f; break;
            case 160: BinaryDataMgr.Instance.propEffectData.iceTime +=0.3f; break;
            case 162: BinaryDataMgr.Instance.propEffectData.burningIceTogether = true; break;
            case 163: BinaryDataMgr.Instance.propEffectData.canBurningAdd = true; break;
            case 164: BinaryDataMgr.Instance.propEffectData.canBurningInfect = true; break;
        }
    } 
    //更新面板属性
    void ShowAttribute()
    {
        text = GetControl<Text>("Text_Attribute031");
        if (playerInfoClone.hp > playerInfo.hp)
            text.text = string.Format("生命值：<color=#00FF00>{0}</color>", (int)playerInfoClone.hp);
        else if (playerInfoClone.hp < playerInfo.hp)
            text.text = string.Format("生命值：<color=#FF0000>{0}</color>", (int)playerInfoClone.hp);
        else text.text = "生命值：" + playerInfoClone.hp;

        text = GetControl<Text>("Text_Attribute032");
        if (playerInfoClone.absorbProbability > playerInfo.absorbProbability)
            text.text = string.Format("吸取概率%：<color=#00FF00>{0}</color>", (int)playerInfoClone.absorbProbability);
        else if (playerInfoClone.absorbProbability < playerInfo.absorbProbability)
            text.text = string.Format("吸取概率%：<color=#FF0000>{0}</color>", (int)playerInfoClone.absorbProbability);
        else text.text = "吸取概率%：" + playerInfoClone.absorbProbability;

        text = GetControl<Text>("Text_Attribute033");
        if (playerInfoClone.absorbStrength > playerInfo.absorbStrength)
            text.text = string.Format("吸取强度%：<color=#00FF00>{0}</color>", (int)playerInfoClone.absorbStrength);
        else if (playerInfoClone.absorbStrength < playerInfo.absorbStrength)
            text.text = string.Format("吸取强度%：<color=#FF0000>{0}</color>", (int)playerInfoClone.absorbStrength);
        else text.text = "吸取强度%：" + playerInfoClone.absorbStrength;

        text = GetControl<Text>("Text_Attribute034");
        if (playerInfoClone.atk > playerInfo.atk)
            text.text = string.Format("伤害：<color=#00FF00>{0}</color>", (int)playerInfoClone.atk);
        else if (playerInfoClone.atk < playerInfo.atk)
            text.text = string.Format("伤害：<color=#FF0000>{0}</color>", (int)playerInfoClone.atk);
        else text.text = "伤害：" + playerInfoClone.atk;

        text = GetControl<Text>("Text_Attribute035");
        if (playerInfoClone.def > playerInfo.def)
            text.text = string.Format("防御：<color=#00FF00>{0}</color>", (int)playerInfoClone.def);
        else if (playerInfoClone.def < playerInfo.def)
            text.text = string.Format("防御：<color=#FF0000>{0}</color>", (int)playerInfoClone.def);
        else text.text = "防御：" + playerInfoClone.def;

        text = GetControl<Text>("Text_Attribute036");
        if (playerInfoClone.moveSpeed > playerInfo.moveSpeed)
            text.text = string.Format("移动速度：<color=#00FF00>{0}</color>", playerInfoClone.moveSpeed);
        else if (playerInfoClone.moveSpeed < playerInfo.moveSpeed)
            text.text = string.Format("移动速度：<color=#FF0000>{0}</color>", playerInfoClone.moveSpeed);
        else text.text = "移动速度：" + playerInfoClone.moveSpeed;

        text = GetControl<Text>("Text_Attribute037");
        if (playerInfoClone.atkSpeed > playerInfo.atkSpeed)
            text.text = string.Format("攻击速度：<color=#00FF00>{0}</color>", playerInfoClone.atkSpeed);
        else if (playerInfoClone.atkSpeed < playerInfo.atkSpeed)
            text.text = string.Format("攻击速度：<color=#FF0000>{0}</color>", playerInfoClone.atkSpeed);
        else text.text = "攻击速度：" + playerInfoClone.atkSpeed.ToString("F2");

        text = GetControl<Text>("Text_Attribute038");
        if (playerInfoClone.critical > playerInfo.critical)
            text.text = string.Format("暴击率%：<color=#00FF00>{0}</color>", (int)playerInfoClone.critical);
        else if (playerInfoClone.critical < playerInfo.critical)
            text.text = string.Format("暴击率%：<color=#FF0000>{0}</color>", (int)playerInfoClone.critical);
        else text.text = "暴击率%：" + playerInfoClone.critical;

        text = GetControl<Text>("Text_Attribute039");
        if (playerInfoClone.coin > playerInfo.coin)
            text.text = string.Format("金币加成：<color=#00FF00>{0}</color>", (int)playerInfoClone.coin);
        else if (playerInfoClone.coin < playerInfo.coin)
            text.text = string.Format("金币加成：<color=#FF0000>{0}</color>", (int)playerInfoClone.coin);
        else text.text = "金币加成：" + playerInfoClone.coin;

        text = GetControl<Text>("Text_Attribute040");
        if (playerInfoClone.repel > playerInfo.repel)
            text.text = string.Format("击退：<color=#00FF00>{0}</color>", playerInfoClone.repel);
        else if (playerInfoClone.repel < playerInfo.repel)
            text.text = string.Format("击退：<color=#FF0000>{0}</color>", playerInfoClone.repel);
        else text.text = "击退：" + playerInfoClone.repel;

        text = GetControl<Text>("Text_Attribute041");
        if (playerInfoClone.range > playerInfo.range)
            text.text = string.Format("攻击范围：<color=#00FF00>{0}</color>", (int)playerInfoClone.range);
        else if (playerInfoClone.range < playerInfo.range)
            text.text = string.Format("攻击范围：<color=#FF0000>{0}</color>", (int)playerInfoClone.range);
        else text.text = "攻击范围：" + playerInfoClone.range;

        text = GetControl<Text>("Text_Attribute042");
        if (playerInfoClone.pierce > playerInfo.pierce)
            text.text = string.Format("穿透：<color=#00FF00>{0}</color>", (int)playerInfoClone.pierce);
        else if (playerInfoClone.pierce < playerInfo.pierce)
            text.text = string.Format("穿透：<color=#FF0000>{0}</color>", (int)playerInfoClone.pierce);
        else text.text = "穿透：" + playerInfoClone.pierce;

        text = GetControl<Text>("Text_Attribute043");
        if (playerInfoClone.pierceDamage > playerInfo.pierceDamage)
            text.text = string.Format("穿透伤害%：<color=#00FF00>{0}</color>", (int)playerInfoClone.pierceDamage);
        else if (playerInfoClone.pierceDamage < playerInfo.pierceDamage)
            text.text = string.Format("穿透伤害%：<color=#FF0000>{0}</color>", (int)playerInfoClone.pierceDamage);
        else text.text = "穿透伤害%：" + playerInfoClone.pierceDamage;

        text = GetControl<Text>("Text_Attribute044");
        if (playerInfoClone.specialDamage > playerInfo.specialDamage)
            text.text = string.Format("特效伤害：<color=#00FF00>{0}</color>", (int)playerInfoClone.specialDamage);
        else if (playerInfoClone.specialDamage < playerInfo.specialDamage)
            text.text = string.Format("特效伤害：<color=#FF0000>{0}</color>", (int)playerInfoClone.specialDamage);
        else text.text = "特效伤害：" + playerInfoClone.specialDamage;

        text = GetControl<Text>("Text_Attribute045");
        if (playerInfoClone.growth > playerInfo.growth)
            text.text = string.Format("成长值：<color=#00FF00>{0}</color>", (int)playerInfoClone.growth);
        else if (playerInfoClone.growth < playerInfo.growth)
            text.text = string.Format("成长值：<color=#FF0000>{0}</color>", (int)playerInfoClone.growth);
        else text.text = "成长值：" + playerInfoClone.growth;

        text = GetControl<Text>("Text_Attribute046");
        if (playerInfoClone.lucky > playerInfo.lucky)
            text.text = string.Format("幸运：<color=#00FF00>{0}</color>", (int)playerInfoClone.lucky);
        else if (playerInfoClone.lucky < playerInfo.lucky)
            text.text = string.Format("幸运：<color=#FF0000>{0}</color>", (int)playerInfoClone.lucky);
        else text.text = "幸运：" + playerInfoClone.lucky;
    }
    #endregion
    #region 鼠标进入事件
    void CustomPropEvent(Image image=null)
    {
        UnityAction<BaseEventData> enterCallback=EnterImageCallback;
        UnityAction<BaseEventData> exitCallback = ExitCubeCallback;
        if (image == null)
        {
            for (int i = 1; i < 4; i++)
            {
                //正面按钮
                image = cube.transform.Find($"{i}/Button00{i}").GetComponent<Image>();
                UIManager.AddCustomEventListener(image, EventTriggerType.PointerEnter, enterCallback);
                UIManager.AddCustomEventListener(image, EventTriggerType.PointerExit, exitCallback);
                //背面按钮
                image = GetControl<Image>($"Button_OppositeSide00{i + 3}");
                UIManager.AddCustomEventListener(image, EventTriggerType.PointerEnter, enterCallback);
                UIManager.AddCustomEventListener(image, EventTriggerType.PointerExit, exitCallback);
            }
        }
        else
        {
            UIManager.AddCustomEventListener(image, EventTriggerType.PointerEnter, enterCallback);
            UIManager.AddCustomEventListener(image, EventTriggerType.PointerExit, exitCallback);
        }
    }
    void EnterImageCallback(BaseEventData data)
    {
        imageIndex = (data as PointerEventData).pointerEnter.GetItemID<Image>();
        int propId = 0;
        if (imageIndex > 6)
        {
            propId = imageIndex;
        }
        else
        {
            if (imageIndex < 4)
                PoolMgr.Instance.GetObj("Prefab/Sound/CubeRotate");
            propId = props[imageIndex].Item1;
            if (imageIndex >= 4)
            {
                if (BinaryDataMgr.Instance.propEffectData.canFindOppositeFirst)
                {
                    if (imageIndex == canFindOppositeIndex)
                    {
                        propId = props[imageIndex].Item1 + 400;
                    }
                    else if (!alreadyFindOpposite && BinaryDataMgr.Instance.propEffectData.canFindOppositeRandom)
                    {
                        propId = props[imageIndex].Item1 + 400;
                        canFindOppositeIndex = imageIndex;
                        alreadyFindOpposite = true;
                    }
                    else if (!BinaryDataMgr.Instance.propEffectData.canFindOppositeRandom)
                    {
                        if (imageIndex == indexCanFindOppositeRandom)
                            propId = props[imageIndex].Item1 + 400;
                    }
                }
                else if (BinaryDataMgr.Instance.propEffectData.canFindOppositeRandom)
                {
                    if (imageIndex == indexCanFindOppositeRandom)
                        propId = props[imageIndex].Item1 + 400;
                }
            }
        }
        UIManager.Instance.ShowPanel<PanelInfo>("PanelInfo", (panelInfo) =>
        {
            //1-200基本道具，200-400未知好道具，400-600未知坏，600-800已知好，800-1000已知坏
            panelInfo.itemID = propId;
            Debug.Log(propId);
        },true);
    }
    void ExitCubeCallback(BaseEventData data)
    {
        UIManager.Instance.HidePanel("PanelInfo");
        imageIndex = 0;
        
    }
    //方块正面旋转
    void CubeRotate()
    {
        switch (imageIndex)
        {
            case 0:
                cube.transform.rotation = Quaternion.Slerp(cube.transform.rotation,
                    Quaternion.Euler(35.264f, 45, 0), Time.deltaTime * 20);
                cube.transform.localScale = cubeScale;
                break;
            case 1:
                cube.transform.rotation = Quaternion.Slerp(cube.transform.rotation, 
                    Quaternion.Euler(0, 0, 0), Time.deltaTime * 10);
                cube.transform.localScale = cubeScale * scaleNum;
                break;
            case 2:
                cube.transform.rotation = Quaternion.Slerp(cube.transform.rotation,
                Quaternion.Euler(90, 0, 0), Time.deltaTime * 10);
                cube.transform.localScale = cubeScale * scaleNum;
                break;
            case 3:
                cube.transform.rotation = Quaternion.Slerp(cube.transform.rotation,
                Quaternion.Euler(0, 90, 0), Time.deltaTime * 10);
                cube.transform.localScale = cubeScale * scaleNum;
                break;
            case >=4:
                imageIndex = 0;
                break;
        }
    }
    //背面旋转
    IEnumerator BackRotateCoroutine(int OpposideIndex)
    {
        isBackRotating = true;
        float time = 0;
        switch (OpposideIndex)
        {
            case 4:
                quaternion = Quaternion.Euler(0, -180f, 0);
                break;
            case 5:
                quaternion = Quaternion.Euler(-90, 0, 0);
                break;
            case 6:
                quaternion = Quaternion.Euler(0, -90, 0);
                break;
        }
        cube.transform.localScale = cubeScale * scaleNum;
        while (time < 0.8f)
        {
            cube.transform.rotation = Quaternion.Slerp(cube.transform.rotation,
                    quaternion, Time.deltaTime * 10);
            yield return time+=Time.deltaTime;
        }
        imageIndex = 0;
        isBackRotating = false;
    }
    //属性文本鼠标进入
    void CustomTextEvent()
    {
        UnityAction<BaseEventData> enterCallback = EnterTextCallback;
        UnityAction<BaseEventData> exitCallback = ExitTextCallback;
        for (int i = 0; i < attributeCount; i++)
        {
            Text attributeText = GetControl<Text>(string.Format("Text_Attribute0{0}", i + 31));
            UIManager.AddCustomEventListener(attributeText, EventTriggerType.PointerEnter, enterCallback);
            UIManager.AddCustomEventListener(attributeText, EventTriggerType.PointerExit, exitCallback);
        }
    }
    void EnterTextCallback(BaseEventData eventData)
    {
        int textIndex = (eventData as PointerEventData).pointerEnter.GetItemID<Text>(false);
        UIManager.Instance.ShowPanel<PanelInfo>("PanelInfo", (panelInfo) =>
        {
            panelInfo.playerInfoClone = playerInfoClone;
            panelInfo.itemID = textIndex;
        },true);

    }
    void ExitTextCallback(BaseEventData eventData)
    {
        UIManager.Instance.HidePanel("PanelInfo");
    }
    #endregion
    #region 抽道具
    //刷新
    void Refresh()
    {
        if(playerInfoClone.ownCoins < refreshCost)
        {
            CoinNotEnough();
            return;
        }
        playerInfoClone.ownCoins-=refreshCost;
        UpdateCoin();
        refreshCost += currentWave;
        TMP_Text text = GetControl<TMP_Text>("Text_Refresh");
        text.text = $"刷新<sprite name=coin>{refreshCost}";
        //查看道具效果
        indexCanFindOppositeRandom = UnityEngine.Random.Range(4, 7);
        alreadyFindOpposite=false;
        canFindOppositeIndex = -1;
        //音效
        PoolMgr.Instance.GetObj("Prefab/Sound/CubeRunSound");
        props.Clear();
        cubeAnimator.enabled=true;
        cubeAnimator.SetTrigger("Run");
        //重置失效按钮
        for (int i = 1; i < 4; ++i)
        {
            panelButton = GetControl<Button>($"Button_OppositeSide00{i + 3}");
            panelButton.interactable = true;
            cubeButton = cube.transform.Find($"{i}/Button00{i}").GetComponent<Button>();
            cubeButton.interactable = true;
        }
        
        for (int i = 1;i<4;++i)
        {
            PropInfo propInfo=GetProp(i);
            Image image = cube.transform.Find($"{i}/Button00{i}").GetComponent<Image>();
            image.sprite = ResMgr.Instance.Load<Sprite>("UI/Icon/PropIcon/" + propInfo.id);
            if (UnityEngine.Random.Range(0f, 1f) <= (playerInfoClone.lucky+50)/100f)
            {
                props.Add(i+3,(propInfo.id+200, false));
            }
            else
            {
                props.Add(i+3, (propInfo.id+400, true));
            }
        }
    }
    //抽道具
    PropInfo GetProp(int i)
    {
        int selectedType = SelectTypeByweight();
        int selectedQuality = SelectQualityByWeight();
        PropInfo propInfo=GetRandomProp(selectedType, selectedQuality);
        
        if (!props.Any(pair=>pair.Value.Item1==propInfo.id))
        {
            props.Add(i, (propInfo.id,false));
            return propInfo;
        }
        else
        {
            return GetProp(i);
        }

    }
    //选类型
    int SelectTypeByweight()
    {
        float totalWeight = 0;
        foreach (var typeWeight in propWeightData.typeWeights)
        {
            totalWeight += typeWeight.weight;
        }
        float randomValue = UnityEngine.Random.Range(0, totalWeight);
        float currentWeight = 0;
        foreach (var typeWeight in propWeightData.typeWeights)
        {
            currentWeight += typeWeight.weight;
            if (randomValue <= currentWeight)
                return typeWeight.type;
        }
        return propWeightData.typeWeights[0].type;
    }
    //选品质
    int SelectQualityByWeight()
    {
        float totalWeight = 0;
        foreach (var qualityWeight in propWeightData.qualityWeights)
        {
            totalWeight += qualityWeight.weight;
        }
        float randomValue = UnityEngine.Random.Range(0, totalWeight);
        float currentWeight = 0;
        foreach (var qualityWeight in propWeightData.qualityWeights)
        {
            currentWeight += qualityWeight.weight;
            if (randomValue <= currentWeight)
                return qualityWeight.quality;
        }
        return propWeightData.qualityWeights[0].quality;
    }
    //随机道具
    PropInfo GetRandomProp(int selectedType, int selectedQuality)
    {
        List<PropInfo> propsTemp = propInfoContainerClone.dataDic.Values
            .Where(propInfo=> propInfo.type==selectedType&& propInfo.quality==selectedQuality).ToList();
        if(propsTemp.Count==0)
        {
            
            propsTemp = propInfoContainerClone.dataDic.Values.Where
            (propInfo => propInfo.type == selectedType && propInfo.quality == selectedQuality-1).ToList();
        }
        int randomIndex= UnityEngine.Random.Range(0, propsTemp.Count);
        return propsTemp[randomIndex];
    }
    #endregion
    void UpdateCoin()
    {
        TMP_Text text = GetControl<TMP_Text>("Text_Coin");
        text.text="金币："+playerInfoClone.ownCoins.ToString();
    }
    void ShowText()
    {
        TMP_Text kill = GetControl<TMP_Text>("Text_Kill");
        kill.text="杀敌："+playerInfoClone.kill.ToString();
        TMP_Text damageText = GetControl<TMP_Text>("Text_Atk");
        damageText.text="伤害："+playerInfoClone.damage.ToString();
        TMP_Text text_NextWave = GetControl<TMP_Text>("Text_NextWave");
        text_NextWave.text = $"下一波  第{currentWave + 1}波";
    }
    private void OnDestroy()
    {
        Destroy(cube);
    }
    void CoinNotEnough()
    {
        UIManager.Instance.ShowPanel<PanelTip>("PanelTip", (panelTip) =>
        {
            Text text_Title = panelTip.GetControl<Text>("Text_Title");
            Text text_Content = panelTip.GetControl<Text>("Text_Content");
            text_Title.text = "提示";
            text_Content.text = "金币不足";
        },true);
    }
}
