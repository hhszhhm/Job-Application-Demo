using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class Main : MonoBehaviour
{
    public Transform playerSpawn;
    public GameObject player;
    public AudioSource audioSource;
    void Awake()
    {
        SceneMgr.Instance.playerSpawn=playerSpawn;
        SceneMgr.Instance.player=player;
        SceneMgr.Instance.audioSource=audioSource;
        BinaryDataMgr.Instance.Load<PropInfoContainer>("wu") ;
        SceneMgr.Instance.BeginScene();
        //SceneMgr.Instance.PropScene();
        //SceneMgr.Instance.GameScene();
    }
    private void Start()
    {
        
    }
}
