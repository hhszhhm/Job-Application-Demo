using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundKind
{
    Other,
    Monster1Akt,
    Shot,
}

public class Sound : MonoBehaviour
{
    AudioSource m_AudioSource;
    public SoundKind soundKind;
    float volume=1;
    private void OnEnable()
    {
        volume = BinaryDataMgr.Instance.setData.soundVolume;
        if (m_AudioSource != null)
        {
            if (soundKind == SoundKind.Shot)
                m_AudioSource.volume = volume * 0.2f;
            else if (soundKind == SoundKind.Monster1Akt)
                m_AudioSource.volume = volume * 1.2f;
            else m_AudioSource.volume = volume;
            m_AudioSource.Play();
        }
        StartCoroutine(ToPoolCoroutine());
        
    }
    private void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
        volume = BinaryDataMgr.Instance.setData.soundVolume;
        if(soundKind == SoundKind.Shot)
            m_AudioSource.volume = volume * 0.2f;
        else if (soundKind == SoundKind.Monster1Akt)
            m_AudioSource.volume = volume * 1.2f;
        else m_AudioSource.volume = volume;
    }
    IEnumerator ToPoolCoroutine()
    {
        yield return new WaitForSeconds(1f);
        PoolMgr.Instance.PushObj(gameObject.name, gameObject);
    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
