using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PanelGame : BasePanel
{
    [Header("准星设置")]       
    public float normalSize = 50f;        // 正常大小
    public float expandedSize = 80f;      // 扩大后大小
    public float expansionSpeed = 10f;    // 扩大速度
    public float recoverySpeed = 5f;      // 恢复速度

    private Vector2 targetSize;
    private Vector2 targetSize2;
    private RectTransform crosshair;
    private RectTransform crosshair2;
    Image image_Crosshair;
    Image image_Crosshair2;
    bool isHiting;
    bool isExpand;

    [Header("伤害图标")]
    public float radius=100;
    public float angle = 60;
    public float indicatorFlyTime = 0.3f;
    public float FlyToLeftTime = 0.3f;
    public float togetherTime = 0.2f;
    float bigShake = 0.2f;
    public float big2smallMoveTime = 0.1f;

    int bigNum = 0;
    bool isSpawningBig=false;
    int leftSideDamage = 0;
    int pool100Damage = 0;
    RectTransform leftSide;
    RectTransform bigSpawnPositon;
    RectTransform coin;
    List<RectTransform> smallIndicators = new List<RectTransform>();
    List<RectTransform> leftIcons = new List<RectTransform>();
    string icon1000Name = "UI/Panel/Image_1000Indicator";
    string icon500Name = "UI/Panel/Image_500Indicator";
    string icon100Name = "UI/Panel/Image_100Indicator";

    //事件
    UnityAction<bool> Aim;
    UnityAction<bool> Atk;
    UnityAction<List<HitData>> HitData;
    UnityAction MonsterDead;
    //属性
    PlayerInfo playerInfoClone;
    PropEffectData propEffectData;
    public float tempHp;
    TMP_Text text_hp;
    Image image_hp;
    TMP_Text text_coin;
    bool hasDead;
    //标题
    TMP_Text text_Time;
    TMP_Text text_WaveNum;
    float waveDuration;
    //float time = 0;
    private void Start()
    {
        #region 准星
        image_Crosshair = GetControl<Image>("Image_Crosshair");
        image_Crosshair2= GetControl<Image>("Image_Crosshair2");
        crosshair =image_Crosshair.GetComponent<RectTransform>();
        crosshair2 =image_Crosshair2.GetComponent<RectTransform>();
        #endregion
        #region 伤害图标
        leftSide = GetControl<Text>("Text_LeftSide").GetComponent<RectTransform>();
        bigSpawnPositon = GetControl<Image>("Image_1000IndicatorPosition").GetComponent<RectTransform>();
        coin=GetControl<TMP_Text>("Text_Coin").GetComponent <RectTransform>();
        
        targetSize = new Vector2(normalSize, normalSize);
        targetSize2 = new Vector2(expandedSize, expandedSize);
        crosshair.sizeDelta = targetSize;
        crosshair2.sizeDelta = targetSize;
        Aim += OnAim;
        Atk += OnAtk;
        HitData += OnHitData;
        EventCenter.Instance.AddEventListener("瞄准", Aim);
        EventCenter.Instance.AddEventListener("攻击", Atk);
        EventCenter.Instance.AddEventListener("伤害数字",HitData);
        #endregion
        #region 属性
        playerInfoClone = BinaryDataMgr.Instance.playerInfoClone;
        propEffectData = BinaryDataMgr.Instance.propEffectData;
        tempHp =playerInfoClone.hp;
        text_hp = GetControl<TMP_Text>("Text_Hp");
        image_hp = GetControl<Image>("Image_Hp");
        text_coin = GetControl<TMP_Text>("Text_Coin");
        MonsterDead += OnMonsterDead;
        EventCenter.Instance.AddEventListener("怪物死亡", MonsterDead);
        #endregion
        #region Title
        text_Time=GetControl<TMP_Text>("Text_Time");
        text_WaveNum = GetControl<TMP_Text>("Text_WaveNum");
        text_WaveNum.text = $"第{WaveMgr.Instance.currentWave}波";
        waveDuration =WaveMgr.Instance.waveDuration;
        StartCoroutine(CountDown());
        #endregion
    }
    private void Update()
    {
        PanelUpdate();
        //time += Time.deltaTime;
        if (tempHp <= 0 && !hasDead)
        {
            EventCenter.Instance.EventTrigger("玩家死亡");
            hasDead = true;
        }
            
    }
    #region 事件
    void OnAim(bool v)
    {
        if (v)
        {
            image_Crosshair.enabled = true;
        }
        else
        {
            image_Crosshair.enabled = false;
        }
    }
    void OnAtk(bool value)
    {
        if (value)
        {
            targetSize = new Vector2(expandedSize, expandedSize);
        }
        else
        {
            targetSize = new Vector2(normalSize, normalSize);
        }
    }
    void OnHitData(List<HitData> hitDatas)
    {
        foreach (HitData hitData in hitDatas)
        {
            CreateHitText(hitData);
        }
        HitEventSystem.Clear();
    }
    void OnMonsterDead()
    {
        playerInfoClone.ownCoins += (int)(playerInfoClone.coin>0? playerInfoClone.coin:0);
        playerInfoClone.kill++;
        if (playerInfoClone.growth <= 0) return;
        if (propEffectData.atkSpeedGrowth)
            playerInfoClone.atkSpeed += playerInfoClone.growth / 100f;
        if (propEffectData.rangeGrowth)
            playerInfoClone.range += playerInfoClone.growth;
        if (propEffectData.moveSpeedGrowth)
            playerInfoClone.moveSpeed += playerInfoClone.growth / 200f;
        if (propEffectData.hpGrowth)
            playerInfoClone.hp += playerInfoClone.growth;
        if (propEffectData.specialGrowth)
            playerInfoClone.specialDamage += playerInfoClone.growth;
        if (propEffectData.pierceDamageGrowth)
            playerInfoClone.pierceDamage += playerInfoClone.growth;
    }
    IEnumerator CountDown()
    {
        while (waveDuration > 0)
        {
            text_Time.text =((int)(waveDuration+1)).ToString();
            waveDuration-=Time.deltaTime;
            yield return null;
        }
        EndWave();
    }
    #endregion
    #region 伤害图标
    public void ProcessDamage(int damage)
    {
        if (damage >= 1000)
        {
            ProcessBigDamage(damage);
        }
        else ProcessSmallDamage(damage);
    }
    void ProcessBigDamage(int damage)
    {
        int num = damage / 1000;
        bigNum += num;

        int remainder = damage % 1000;
        if (remainder > 0)
        {
            ProcessSmallDamage(remainder);
        }
    }
    IEnumerator SpawnBigCoroutine()
    {
        isSpawningBig = true;
        while(bigNum>0)
        {
            bigNum--;
            //初始化
            GameObject bigIndicator = PoolMgr.Instance.GetObj(icon1000Name);
            bigIndicator.transform.SetParent(transform, false);
            RectTransform bigTransform = bigIndicator.GetComponent<RectTransform>();
            bigTransform.position = bigSpawnPositon.position;
            bigTransform.localScale = Vector3.one;
            CanvasGroup canvasGroup = bigIndicator.GetComponent<CanvasGroup>();
            canvasGroup.alpha = 1;
            //音效
            PoolMgr.Instance.GetObj("Prefab/Sound/1kDamage");
            //动画
            Sequence bigSequence = DOTween.Sequence();
            bigSequence.Append(bigTransform.DOShakeRotation(bigShake, 20f));
            bigSequence.Append(bigTransform.DOMove(coin.position, big2smallMoveTime).SetEase(Ease.InBack));
            bigSequence.Join(bigTransform.DOScale(Vector3.one * 0.3f, big2smallMoveTime));
            bigSequence.OnComplete(() =>
            {
                PoolMgr.Instance.PushObj("UI/Panel/Image_1000Indicator", bigIndicator);
                playerInfoClone.ownCoins += 10;
            });
            yield return new WaitForSeconds(bigShake+0.05f);
        }
        isSpawningBig=false;
    }
    void ProcessSmallDamage(int damage)
    {
        smallIndicators.Clear();
        if (leftSideDamage+damage+pool100Damage>=1000)
        {
            bigNum++;
            damage = damage + leftSideDamage+pool100Damage - 1000;
            leftSideDamage = 0;
            pool100Damage = 0;
            ClearLeftSide();
        }
        int remainder = damage % 100;
        pool100Damage += remainder;
        if (pool100Damage >= 100)
        {
            SpawnSmallIndicator(false);
            leftSideDamage += 100;
            pool100Damage -= 100;
        }
        int index100 = damage / 100;
        if (index100 >= 5)
        {
            SpawnSmallIndicator(true);
            index100 -= 5;
            leftSideDamage += 500;
        }
        if (index100 > 0)
        {
            for (int i = 0; i < index100; i++)
            {
                SpawnSmallIndicator(false);
                leftSideDamage += 100;
            } 
        }
        //动画
        float intervalAngle = angle / (smallIndicators.Count + 1);
        int completeIndex = 0;
        for (int i = 0;i < smallIndicators.Count; i++)
        {
            RectTransform currentRT=smallIndicators[i];
            Vector3 spawnOffset=Quaternion.Euler(0,0,-angle/2+intervalAngle*(i+1))*-Vector3.right*radius;
            Vector3 spawnPos = crosshair.position + spawnOffset;
            Sequence sequence = DOTween.Sequence();
            sequence.Append(currentRT.DOMove(spawnPos, indicatorFlyTime).SetEase(Ease.InBack));
            sequence.Join(currentRT.DOScale(Vector3.one * 0.3f, indicatorFlyTime).SetEase(Ease.InBack));
            sequence.AppendInterval(0.1f);
            sequence.Append(currentRT.DOMove(leftSide.position, FlyToLeftTime).SetEase(Ease.InOutQuad));
            sequence.Join(currentRT.DOScale(Vector3.one, FlyToLeftTime).SetEase(Ease.InOutQuad));
            sequence.OnComplete(() =>
            {
                currentRT.SetParent(leftSide,false);
                if(currentRT.gameObject.name == icon500Name)
                    currentRT.SetAsFirstSibling();

                completeIndex++;
                if (completeIndex == smallIndicators.Count)
                {
                    if (leftSideDamage >= 500)
                        TryMergeLeftIcons();
                }
            });
        }
    }
    void SpawnSmallIndicator(bool is500)
    {
        GameObject indicator = PoolMgr.Instance.GetObj(is500?icon500Name:icon100Name);
        indicator.transform.SetParent(transform, false);
        RectTransform indicatorRT = indicator.GetComponent<RectTransform>();
        indicatorRT.position = crosshair.position;
        indicatorRT.localScale = Vector3.zero;
        smallIndicators.Add(indicatorRT);
        leftIcons.Add(indicatorRT);
    }
    void ClearLeftSide()
    {
        foreach(var rt in leftIcons)
        {
            GameObject obj=rt.gameObject;
            if (obj.name == icon100Name)
                PoolMgr.Instance.PushObj(obj.name, obj);
            else PoolMgr.Instance.PushObj(icon500Name, obj);
        }
        leftIcons.Clear();
    }
    void TryMergeLeftIcons()
    {
        foreach(var rt in leftIcons)
        {
            if(rt.gameObject.name == icon500Name)
                return;
        }
        int index = 5;
        foreach(var icon in leftIcons.ToList())
        {
            if (index > 0)
            {
                if (icon.gameObject.name == icon100Name)
                {
                    PoolMgr.Instance.PushObj(icon100Name, icon.gameObject);
                    index--;
                    leftIcons.Remove(icon);
                }
            }
        }
        GameObject icon500=PoolMgr.Instance.GetObj(icon500Name);
        icon500.transform.SetParent(leftSide, false);
        icon500.transform.localScale = Vector3.one;
        leftIcons.Add(icon500.transform as RectTransform);
    }
    #endregion
    //波数结束
    public void EndWave()
    {
        playerInfoClone.ownCoins += leftSideDamage / 100;
    }
    //面板更新
    public void PanelUpdate()
    {
        //数据
        text_hp.text = $"<sprite name=hp> {Mathf.CeilToInt(tempHp)}/{Mathf.CeilToInt(playerInfoClone.hp)}";
        image_hp.rectTransform.offsetMax=new Vector2(-295 * (playerInfoClone.hp - tempHp) / playerInfoClone.hp, image_hp.rectTransform.offsetMax.y);
        text_coin.text = $"<sprite name=coin> {playerInfoClone.ownCoins}";
        //准星射击变化
        crosshair.sizeDelta = Vector2.Lerp(
            crosshair.sizeDelta,
            targetSize,
            Time.deltaTime * (IsShooting() ? expansionSpeed : recoverySpeed)
        );
        if (isHiting)
        {
            crosshair2.sizeDelta = Vector2.Lerp(
            crosshair2.sizeDelta,
            targetSize2,
            Time.deltaTime * (isExpand ? expansionSpeed : recoverySpeed));
        }
        //伤害数字
        HitEventSystem.ProcessBatch();
        //生成大图标
        if (bigNum > 0 && !isSpawningBig)
            StartCoroutine(SpawnBigCoroutine());
        if (bigNum > 2)
        {
            bigShake = 0.05f;
        }
    }
    #region 准星
    //判断准星是否该扩大
    void IsExpand(bool v)
    {
        if (v)
        {
            targetSize2 = new Vector2(expandedSize*1.2f,expandedSize * 1.2f);
            isExpand=true;
        }
        else 
        {
            targetSize2 = new Vector2(normalSize, normalSize);
            isExpand = false;
        }
    }
    public void HitMonster(bool isExpand)
    {
        isHiting = true;
        image_Crosshair2.enabled=true;
        IsExpand(isExpand);
        //image_Crosshair.color=Color.red;
        image_Crosshair.enabled=false;
    }
    public void MissMonster(bool value)
    {
        isHiting = false;
        image_Crosshair2.enabled=false;
        if (value) 
            image_Crosshair.enabled = true;
    }
    //是否射击
    bool IsShooting()
    {
        return targetSize.x > normalSize;
    }
    //创造伤害数字
    private void CreateHitText(in HitData hitData)
    {
        
        GameObject text_Hit = PoolMgr.Instance.GetObj("UI/Panel/Text_Hit");
        //Debug.Log(time);
        //time = 0;
        text_Hit.transform.SetParent(transform,false);
        HitText hitText=text_Hit.GetComponent<HitText>();

        Vector2 screenPosition = Camera.main.WorldToScreenPoint(hitData.worldPosition);
        Vector2 nowPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform as RectTransform,
            screenPosition,
            UIManager.Instance.UICamera,
            out nowPos
            );
        text_Hit.transform.localPosition = nowPos;
        hitText.Init(nowPos,hitData.damages,hitData.hitTypes);
    }
    #endregion
    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener("瞄准", Aim);
        EventCenter.Instance.RemoveEventListener("攻击", Atk);
        EventCenter.Instance.RemoveEventListener("伤害数字", HitData);
        EventCenter.Instance.RemoveEventListener("怪物死亡", MonsterDead);
    }
}
