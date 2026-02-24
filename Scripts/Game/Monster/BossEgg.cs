using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class BossEgg : MonoBehaviour
{
    public MonsterKind monsterKind=MonsterKind.Boss;
    public void MonsterSpawn()
    {
        GameObject monster = PoolMgr.Instance.GetObj("Prefab/Boss");
        if (monster != null)
        {
            monster.transform.position = transform.position;
            monster.transform.rotation = transform.rotation;
            PoolMgr.Instance.PushObj("Prefab/BossEgg", gameObject);
        }
    }
}
