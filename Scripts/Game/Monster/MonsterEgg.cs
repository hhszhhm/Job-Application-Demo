using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class MonsterEgg : Enemy
{
    public MonsterKind eggSpawnKind;
    public AnimationCurve Monster2Probability = AnimationCurve.Linear(0.1f, 0, 1, 0.5f);
    protected override void OnEnable()
    {
        monsterKind = MonsterKind.Monster1Egg;
        base.OnEnable();
        float temp = Random.Range(0f, 1f);
        if (temp < Monster2Probability.Evaluate(currentWave / (float)maxWaves))
            eggSpawnKind = MonsterKind.Monster2;
        else eggSpawnKind = MonsterKind.Monster1;
    }
    public void MonsterSpawn()
    {
        GameObject monster = null;
        if (eggSpawnKind == MonsterKind.Monster1)
        {
            monster = PoolMgr.Instance.GetObj("Prefab/Monster1");
        }
        else if (eggSpawnKind == MonsterKind.Monster2)
        {
            monster = PoolMgr.Instance.GetObj("Prefab/Monster2");
        }
        //else if( monsterKind == MonsterKind.Boss)
        //{
        //    monster= PoolMgr.Instance.GetObj("Prefab/Boss");
        //}
        if (monster != null)
        {
            monster.transform.position = transform.position;
            monster.transform.rotation = transform.rotation;
            PoolMgr.Instance.PushObj("Prefab/MonsterEgg", gameObject);
            WaveMgr.Instance.activeEnemies.Remove(this);
        }
    }
    protected override void Died()
    {
        base.Died();
        PoolMgr.Instance.PushObj("Prefab/MonsterEgg", gameObject);
    }
}
