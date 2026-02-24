using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class VFX : MonoBehaviour
{
    ParticleSystem particle;
    private void OnEnable()
    {
        if (particle != null)
            particle.Play();
        StartCoroutine(ToPoolCoroutine());
    }
    private void Start()
    {
        particle = GetComponent<ParticleSystem>();
    }
    IEnumerator ToPoolCoroutine()
    {
        yield return new WaitForSeconds(0.3f);
        PoolMgr.Instance.PushObj(gameObject.name, gameObject);
    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
