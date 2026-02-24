using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class VFXempty : MonoBehaviour
{
    private void OnEnable()
    {
        StartCoroutine(ToPoolCoroutine());
    }
    IEnumerator ToPoolCoroutine()
    {
        yield return new WaitForSeconds(7f);
        PoolMgr.Instance.PushObj(gameObject.name, gameObject);
    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
