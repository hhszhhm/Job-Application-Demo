using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SetData 
{
    public int moveRotateSpeed;
    public int aimRotateSpeed;
    public bool leftOrRight;
    public float bkVolume;
    public float soundVolume;
    public SetData()
    {
        moveRotateSpeed = 70;
        aimRotateSpeed = moveRotateSpeed / 2;
        leftOrRight = false;
        soundVolume = 1;
        bkVolume = 1;
    }
}
