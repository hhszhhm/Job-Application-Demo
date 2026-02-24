using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public static class ExpandMethod 
{
    readonly static string[] targetFields = {
        "hp", "atk", "def", "moveSpeed", "critical", "atkSpeed",
        "absorbProbability", "absorbStrength", "coin", "repel",
        "range", "pierce", "pierceDamage", "specialDamage",
        "growth", "lucky"
    };
    static PropInfoContainer propInfoContainer=BinaryDataMgr.Instance.GetTable<PropInfoContainer>();
    /// <summary>
    /// 找鼠标进入的物体ID
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="obj"></param>
    /// <param name="isfather">是否找的是父对象</param>
    /// <returns></returns>
    public static int GetItemID<T>(this GameObject obj,bool isFather=true) where T : Component
    {
        string name = isFather? obj.GetComponentInParent<T>().gameObject.name:obj.name;
        string lastThree = name.Length >= 3 ? name.Substring(name.Length - 3) : "";
        int index = int.Parse(lastThree);
        return index;

    }
    public static List<(string,float)> GetPropAttribute(int propID)
    {
        Type type = typeof(PropInfo);
        List<(string, float)> results = new List<(string, float)>();
        FieldInfo field;
        foreach (string fieldName in targetFields)
        {
            field = type.GetField(fieldName);
            if (field != null)
            {
                float value = (float)field.GetValue(propInfoContainer.dataDic[propID]);
                if (value > 0)
                    results.Add((fieldName, value));
            }
        }
        foreach (string fieldName in targetFields)
        {
            field = type.GetField(fieldName);
            if (field != null)
            {
                float value = (float)field.GetValue(propInfoContainer.dataDic[propID]);
                if (value < 0)
                    results.Add((fieldName, value));
            }
        }
        return results;
    }
}
