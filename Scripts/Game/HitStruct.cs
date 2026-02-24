using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum HitType
{
    Normal,
    Critical,
    Burning,
    Ice,
    Pierce,
    PierceCritical,
    MoveSpeed,
    Hp,
    Def,
    Repal
}
public struct HitData 
{
    public Vector3 worldPosition;
    public List<float> damages;
    public List<HitType> hitTypes;

    public HitData(in Vector3 worldPosition, List<float> damages, List<HitType> hitTypes)
    {
        this.worldPosition = worldPosition;
        this.damages=damages;
        this.hitTypes = hitTypes;
    }
}
public static class HitEventSystem
{
    private static List<HitData> hitBatch = new List<HitData>();
    public static void AddHit(in Vector3 worldPosition, List<float> damages, List<HitType> hitTypes)
    {
        hitBatch.Add(new HitData(worldPosition, damages, hitTypes));
    }
    public static void ProcessBatch()
    {
        if (hitBatch.Count > 0)
        {
            EventCenter.Instance.EventTrigger("ÉËº¦Êý×Ö", hitBatch);
        }
    }
    public static void Clear()
    {
        hitBatch.Clear();
    }
}