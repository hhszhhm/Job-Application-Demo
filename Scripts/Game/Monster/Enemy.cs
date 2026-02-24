using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MonsterKind
{
    Monster1Egg, 
    Monster2Egg,
    Monster1,
    Monster2,
    Boss
}
public abstract class Enemy : MonoBehaviour
{
    public Material hitMaterial;
    public Material iceMaterial;
    protected Material originalMaterial;
    protected Renderer objectRenderer;
    protected float flashDuration = 0.1f;
    protected Coroutine flashRedCoroutine;
    GameObject pointObject;

    //属性
    public MonsterKind monsterKind;
    MonsterContainer monsterContainer;
    PropEffectData effectData;
    public int currentWave;
    public int maxWaves;
    public float hp;
    public float atk;
    public float moveSpeed;
    public float atkSpeed;
    float baseGrowth;
    float speedGrowth;
    bool isIcing;
    bool isBurning;
    float burningDamage;
    AnimationCurve baseAttributeGrowth = AnimationCurve.Linear(0.1f, 1, 1, 10f);
    public AnimationCurve speedAttributeGrowth = AnimationCurve.Linear(0.1f, 1, 1, 1.2f);

    //动画
    protected Animator animator;
    //protected string className;
    protected virtual void OnEnable()
    {
        WaveMgr.Instance.activeEnemies.Add(this);
        //属性
        monsterContainer = BinaryDataMgr.Instance.GetTable<MonsterContainer>();
        effectData=BinaryDataMgr.Instance.propEffectData;
        currentWave=WaveMgr.Instance.currentWave;
        maxWaves=WaveMgr.Instance.maxWaves;
        baseGrowth = baseAttributeGrowth.Evaluate(currentWave / (float)maxWaves);
        speedGrowth = speedAttributeGrowth.Evaluate(currentWave / (float)maxWaves);
        switch (monsterKind)
        {
            case MonsterKind.Monster1Egg:
                InitAttribute(26);
                break;
            case MonsterKind.Monster2Egg:
                InitAttribute(27);
                break;
            case MonsterKind.Monster1:
                InitAttribute(28);
                break;
            case MonsterKind.Monster2:
                InitAttribute(29);
                break;
            case MonsterKind.Boss:
                InitAttribute(30);
                break;
        }

        //死亡
        MonoMgr.Instance.AddUpdateListener(isDead);
    }
    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
        //受击
        objectRenderer = GetComponentInChildren<Renderer>();
        originalMaterial = objectRenderer.material;
        //className=GetType().Name;
        //hitMaterial = ResMgr.Instance.Load<Material>("Monster/Material/Material_" + className + "Red");
    }
    
    void InitAttribute(int monsterID)
    {
        hp=monsterContainer.dataDic[monsterID].hp * baseGrowth;
        atk = monsterContainer.dataDic[monsterID].atk * baseGrowth;
        atkSpeed = monsterContainer.dataDic[monsterID].atkSpeed * speedGrowth;
        moveSpeed = monsterContainer.dataDic[monsterID].moveSpeed * speedGrowth;
        if(objectRenderer!=null)
        objectRenderer.material= originalMaterial;
        isIcing =false;
        isBurning=false;
    }
    void isDead()
    {
        if (hp <= 0)
            Died();
    }
    #region 受击变红
    protected virtual void FlashRed()
    {
        animator.SetTrigger("Damage");
        if (objectRenderer != null)
        {
            if (flashRedCoroutine != null)
            {
                StopCoroutine(flashRedCoroutine);
            }
            objectRenderer.material = hitMaterial;
            flashRedCoroutine = StartCoroutine(FlashRedCoroutine());
        }
    }
    IEnumerator FlashRedCoroutine()
    {
        yield return new WaitForSeconds(flashDuration);
        if(isIcing)
            objectRenderer.material = iceMaterial;
        else objectRenderer.material = originalMaterial;
        flashRedCoroutine = null;
    }
    #endregion

    public virtual void Hit(in Vector3 worldPosition, List<float> damages, List<HitType> hitTypes)
    {
        FlashRed();
        GameObject impact = PoolMgr.Instance.GetObj("Prefab/VFX/vfx_Impact");
        impact.transform.position = worldPosition;
        impact.transform.rotation = Quaternion.identity;
        HitEventSystem.AddHit(worldPosition, damages, hitTypes );
        HurtEffect(worldPosition,damages, hitTypes);
    }
    protected virtual void Died()
    {
        
        objectRenderer.material = originalMaterial;
        MonoMgr.Instance.RemoveUpdateListener(isDead);
        WaveMgr.Instance.activeEnemies.Remove(this);
        StopAllCoroutines();
    }
    //受伤效果
    void HurtEffect(in Vector3 worldPosition,List<float> damages, List<HitType> hitTypes)
    {
        for (int i = 0; i < hitTypes.Count; i++)
        {
            switch (hitTypes[i])
            {
                case HitType.Burning:
                    if(effectData.canBurningAdd|| !effectData.canBurningAdd && !isBurning)
                    {
                        pointObject = PoolMgr.Instance.GetObj("Prefab/VFX/Empty");
                        pointObject.transform.position = worldPosition;
                        pointObject.transform.SetParent(transform, true);
                        StartCoroutine(BurningCoroutine(damages[i], effectData.canBurningAdd));
                    }
                    if (effectData.burningIceTogether && isIcing)
                        damages[i] *= 1.1f;
                    burningDamage=damages[i];
                    break;
                case HitType.Ice:
                    if (isIcing)
                        StopCoroutine(IceCoroutine());
                    StartCoroutine(IceCoroutine());
                    if (effectData.burningIceTogether && isBurning)
                        damages[i] *= 1.1f;
                    break;
                case HitType.Repal:
                    if (damages[i]>0)
                        transform.Translate(-transform.forward * damages[i]);
                    break;
            }
        }
        foreach(var damage in damages)
        {
            hp-=damage;
        }
    }
    IEnumerator IceCoroutine()
    {
        isIcing = true;
        //冰冻特效
        objectRenderer.material = iceMaterial;
        while (isIcing)
        {
            yield return new WaitForSeconds(effectData.iceTime);
            isIcing=false;
        }
        objectRenderer.material = originalMaterial;
    }
    IEnumerator BurningCoroutine(float burningDamage,bool canBurningAdd)
    {
        if(!canBurningAdd)
            isBurning=true;
        float burningTime = effectData.burningInterval;
        while (burningTime<effectData.burningTime)
        {
            yield return new WaitForSeconds(effectData.burningInterval);
            hp -= burningDamage;
            if (hp<=0&&effectData.canBurningInfect)
            {
                Collider[] colliders;
                colliders = Physics.OverlapSphere(transform.position + Vector3.up * 2,
                                                        5, 1 << LayerMask.NameToLayer("Monster"));
                if (colliders != null && colliders.Length > 0)
                {
                    for (int i = 0; i < colliders.Length; i++)
                    {
                        Enemy enemy = colliders[i].GetComponent<Enemy>();
                        enemy.Hit(enemy.transform.position, new List<float> { burningDamage },
                            new List<HitType> { HitType.Burning });
                    }
                }
            }
            HitEventSystem.AddHit(pointObject.transform.position, new List<float> { burningDamage},
                new List<HitType> { HitType.Burning});
            //火焰特效
            GameObject burning = PoolMgr.Instance.GetObj("Prefab/VFX/vfx_Burning");
            burning.transform.position = pointObject.transform.position+transform.forward*0.5f;
            burning.transform.rotation = Quaternion.identity;
            //灼烧传递逻辑
            burningTime += effectData.burningInterval;
        }
        if (!canBurningAdd)
            isBurning = false;
    }
}
