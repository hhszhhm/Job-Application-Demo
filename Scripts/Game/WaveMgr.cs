using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class WaveMgr : SingletonMono<WaveMgr>
{
    [Header("波次设置")]
    public float waveDuration = 16f;
    public int maxWaves = 10;

    [Header("区域生成设置")]
    public int regionSpawnInterval = 10;

    [Header("刷怪设置")]
    public int minEnemiesToSpawnNext = 5;
    public int baseSpawnCount = 5;
    public int maxEnemies = 100;
    public Transform bossSpawnPlace;

    [Header("难度曲线")]
    public AnimationCurve baseRegionCountCurve = AnimationCurve.Linear(0, 1, 1, 4);
    public AnimationCurve spawnCountCurve = AnimationCurve.Linear(0, 1, 1, 2);
    public AnimationCurve regionSizeCurve = AnimationCurve.Linear(0, 5, 1, 10);

    List<SpawnRegion> activeRegions = new List<SpawnRegion>();
    public List<Enemy> activeEnemies = new List<Enemy>();
    public int currentWave = 0;
    float waveTimer;
    float regionSpawnTimer = 15;
    float radius;
    public bool isWaveActive = false;
    Coroutine waveRun;

    float originAtk;
    PanelGame panelGame;
    private void Start()
    {
        EventCenter.Instance.AddEventListener("玩家死亡", () =>
        {
            EndWave();
            if (currentWave <= maxWaves)
                Defeat();
            else Victory();
            
        });
        EventCenter.Instance.AddEventListener("Boss死亡", () =>
        {
            if(currentWave<=maxWaves)
            {
                EndWave();
                Victory();
            }
        });
    }
    private void Update()
    {
        if (!isWaveActive) return;
        regionSpawnTimer -=Time.deltaTime;
        if (regionSpawnTimer <= 0 || activeEnemies.Count <= minEnemiesToSpawnNext)
        {
            GenerateMonster();
            regionSpawnTimer = regionSpawnInterval;
        } 
         
    }
    public void StartNextWave()
    {
        currentWave++;
        
        if (currentWave == maxWaves)
        {
            GameObject o = PoolMgr.Instance.GetObj("Prefab/BossEgg");
            o.transform.position = bossSpawnPlace.position;
        }
        waveRun=StartCoroutine(WaveRun());
    }
    //每波运行
    IEnumerator WaveRun()
    {
        isWaveActive = true;
        waveTimer = waveDuration;

        PropEffectData effectData = BinaryDataMgr.Instance.propEffectData;
        if(effectData.duringWaveAtkAdd)
        {
            originAtk = BinaryDataMgr.Instance.playerInfoClone.atk;
            StartCoroutine(ChangeAttribute());
        }
        while (waveTimer > 0)
        {
            waveTimer-=Time.deltaTime;
            yield return null;
        }
        //波次结束
        panelGame = UIManager.Instance.GetPanel<PanelGame>("PanelGame");
        if (effectData.duringWaveAtkAdd)
            BinaryDataMgr.Instance.playerInfoClone.atk=originAtk;
        if (panelGame != null) 
            panelGame.EndWave();
        if(currentWave!=maxWaves) 
            SceneMgr.Instance.PropScene();
        EndWave();
    }
    
    //波次结束
    void EndWave()
    {
        isWaveActive = false;
        foreach (var enemy in activeEnemies)
        {
            PoolMgr.Instance.PushObj(enemy.gameObject.name, enemy.gameObject);
        }
        activeEnemies.Clear();

        foreach (var o in activeRegions)
        { 
            PoolMgr.Instance.PushObj("Prefab/SpawnRegion",o.gameObject); 
        }
        activeRegions.Clear();
        Attribute();
        if (currentWave == maxWaves)
        {
            Victory();
            return;
        }
        StopAllCoroutines();
    }
    //胜利
    void Victory()
    {
        UIManager.Instance.ShowPanel<PanelWin>("PanelWin");
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    //失败
    void Defeat()
    {
        UIManager.Instance.ShowPanel<PanelDefeat>("PanelDefeat");
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    //波中改变属性
    IEnumerator ChangeAttribute()
    {
        PlayerInfo playerInfoClone = BinaryDataMgr.Instance.playerInfoClone;
        playerInfoClone.atk *= 0.7f ;
        while(isWaveActive)
        {
            yield return new WaitForSeconds(10f);
            playerInfoClone.atk += originAtk * 0.1f;
        }
    }
    //属性
    void Attribute()
    {
        PlayerInfo playerInfoClone = BinaryDataMgr.Instance.playerInfoClone;
        PropEffectData effectData = BinaryDataMgr.Instance.propEffectData;
        if (effectData.endWaveDefAdd)
            playerInfoClone.def += 3;
        if (effectData.endWaveGetCoin)
            playerInfoClone.ownCoins = Mathf.CeilToInt(playerInfoClone.ownCoins * 1.1f);
        if (playerInfoClone.growth <= 0) return;
        if (effectData.defGrowth)
            playerInfoClone.def+=playerInfoClone.growth;
        if(effectData.luckyGrowth)
            playerInfoClone.lucky += playerInfoClone.growth;

    }
    //刷怪
    void GenerateMonster()
    {
        for (int i = 0; i < GetRegionsForWave(); i++)
        {
            TrySpawnNewRegion();
            Debug.Log($"共生成{i+1}个区域");
        }
        SpawnEnemiesFromAllRegions();
    }
    //每波每轮刷怪区域数
    int GetRegionsForWave()
    {
        return Mathf.FloorToInt(Mathf.FloorToInt(baseRegionCountCurve.Evaluate(currentWave / (float)maxWaves)) *
                ((waveDuration-waveTimer) / (float)waveDuration) + Mathf.FloorToInt(baseRegionCountCurve.Evaluate(currentWave / (float)maxWaves)));
    }
    void TrySpawnNewRegion()
    {
        Vector3 randonPotion=GetRandomRegionPosion();
        CreatSpawnRegion(randonPotion);
    }
    //得到随机的区域位置
    Vector3 GetRandomRegionPosion()
    {
        radius = regionSizeCurve.Evaluate(currentWave / (float)maxWaves);
        float minX = -10f;
        float maxX = 73f;
        float minZ = -55f;
        float maxZ = 75f;

        float safeMinX = minX + radius;
        float safeMaxX = maxX - radius;
        float safeMinZ = minZ + radius;
        float safeMaxZ = maxZ - radius;

        float x = Random.Range(safeMinX, safeMaxX);
        float z = Random.Range(safeMinZ, safeMaxZ);

        return new Vector3(x, 0, z);
    }
    //根据位置创造刷怪区
    void CreatSpawnRegion(Vector3 position)
    {
        SpawnRegion spawnRegion;
        GameObject o = PoolMgr.Instance.GetObj("Prefab/SpawnRegion");
            
        spawnRegion=o.GetComponent<SpawnRegion>();
        spawnRegion.transform.position = position;
        spawnRegion.radius=radius;
            
        activeRegions.Add(spawnRegion);
    }
    //每轮刷怪
    void SpawnEnemiesFromAllRegions()
    {
        if(activeEnemies.Count>=maxEnemies) return;
        int totalSpawnCount = Mathf.Min(Mathf.FloorToInt(baseSpawnCount * spawnCountCurve.Evaluate(currentWave / (float)maxWaves)),
            maxEnemies - activeEnemies.Count);
        Debug.Log($"共有{totalSpawnCount}个出生点");
        int regionSpawnCount = 0;
        if (activeRegions.Count !=0)
            regionSpawnCount = totalSpawnCount / activeRegions.Count;
        Debug.Log($"平均每个有{regionSpawnCount}个出生点");
        foreach (var region in activeRegions)
        {
            if(totalSpawnCount<=0) break;
            region.GenerateSpawnPoints(regionSpawnCount);
            List<Vector3> spawnPoints=region.GetSpawnPoints();
            for (int i = 0; i < regionSpawnCount; i++)
            {
                if(activeEnemies.Count>=maxEnemies) break;
                if (i < spawnPoints.Count)
                {
                    Vector3 spawnPos = spawnPoints[i];
                    GameObject o = PoolMgr.Instance.GetObj("Prefab/MonsterEgg");
                    o.transform.position = spawnPos;
                    o.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                }
                else
                {
                    Debug.LogError($"索引 {i} 超出范围! 有效范围: 0 到 {spawnPoints.Count - 1}");
                    break;
                }
            }
            PoolMgr.Instance.PushObj("Prefab/SpawnRegion", region.gameObject);
        }
        activeRegions.Clear();
    }

    //void OnGUI()
    //{

    //    //GUI.Label(new Rect(10, 10, 300, 20), $"当前波次: {currentWave}");
    //    //GUI.Label(new Rect(10, 30, 300, 20), $"剩余时间: {waveTimer:F1}秒");
    //    GUI.Label(new Rect(10, 70, 300, 20), $"剩余怪物: {activeEnemies.Count}");
    //    //if (GUI.Button(new Rect(10, 90, 300, 20), "下一波"))
    //    //{
    //    //    foreach (var o in activeEnemies)
    //    //    {
    //    //        Destroy(o.gameObject);
    //    //    }
    //    //    activeEnemies.Clear();
    //    //    foreach (var o in activeRegions)
    //    //    { Destroy(o.gameObject); }
    //    //    activeRegions.Clear();
    //    //    if (waveRun != null)
    //    //        StopCoroutine(waveRun);
    //    //    StartNextWave();
    //    //}
    //}
}
