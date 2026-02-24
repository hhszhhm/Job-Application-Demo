using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct QualityWeight
{
    public int quality;
    public float weight;
    public QualityWeight(int quality, float weight)
    {
        this.quality = quality;
        this.weight = weight;
    }
}
public struct TypeWeight
{
    public int type;
    public float weight;
    public TypeWeight(int type, float weight)
    {
        this.type = type;
        this.weight = weight;
    }
}
public class PropWeightData
{
    public List<QualityWeight> qualityWeights ;
    public List<TypeWeight> typeWeights ;
    public int typeNum = 14;
    public PropWeightData()
    {
        qualityWeights = new List<QualityWeight>()
        {
            new QualityWeight(){ quality = 1, weight = 60 },
            new QualityWeight(){ quality = 2, weight = 30 },
            new QualityWeight(){ quality = 3, weight = 10 },
        };
        typeWeights = new List<TypeWeight>();
        for (int i = 0; i < 14; i++)
        {
             typeWeights.Add(new TypeWeight() { type = i, weight = 100/typeNum });
        }
    }
}
