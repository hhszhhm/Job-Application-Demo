using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using UnityEngine;

public class SceneMgr : BaseManager<SceneMgr>
{
    private CinemachineVirtualCamera beginVirtualCamera;
    GameObject begin_Player;
    public Transform playerSpawn;
    public GameObject player;
    public AudioSource audioSource;
    bool isGaming;
    public void BeginScene()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        //背景音乐
        isGaming = false;
        audioSource.clip = ResMgr.Instance.Load<AudioClip>("Music/BK");
        ChangeBKVolume();
        audioSource.Play();
        
        UIManager.Instance.Clear();
        if (beginVirtualCamera == null)
        {
            beginVirtualCamera =ResMgr.Instance.Load<GameObject>("UI/Canvas/BeginVirtualCamera").GetComponent<CinemachineVirtualCamera>();
        }
        beginVirtualCamera.Priority = 20;
        InputMgr.Instance.StartOrEndCheck(false);
        UIManager.Instance.ShowPanel<PanelBegin>("PanelBegin");
        if(begin_Player == null) 
            begin_Player=ResMgr.Instance.Load<GameObject>("Prefab/Begin_Player");
        player.SetActive(false);
    }

    public void GameScene()
    {
        isGaming=true;
        audioSource.clip = ResMgr.Instance.Load<AudioClip>("Music/Battle");
        ChangeBKVolume() ;
        audioSource.Play();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        UIManager.Instance.Clear();
        UIManager.Instance.ShowPanel<PanelGame>("PanelGame", (panelGame) =>
        {
            player.GetComponentInChildren<Body>().panelGame =panelGame;
        });
        GameObject.Destroy(begin_Player);
        if(beginVirtualCamera != null)
            beginVirtualCamera.Priority = 0;
        player.SetActive(true);
        player.transform.position=playerSpawn.position;
        InputMgr.Instance.StartOrEndCheck(true);
        
    }
    public void PropScene()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        isGaming = false;
        ChangeBKVolume();
        audioSource.clip = ResMgr.Instance.Load<AudioClip>("Music/BK");
        audioSource.Play();
        EventCenter.Instance.EventTrigger("瞄准", false);
        player.GetComponentInChildren<Body>().isAttacking=false;
        player.SetActive(false);
        InputMgr.Instance.StartOrEndCheck(false);
        UIManager.Instance.Clear();
        UIManager.Instance.ShowPanel<PanelPropChoose>("PanelPropChoose");
    }
    //调整音量
    public void ChangeBKVolume()
    {
        audioSource.volume=isGaming? BinaryDataMgr.Instance.setData.bkVolume *0.3f: BinaryDataMgr.Instance.setData.bkVolume*0.6f;
        
    }
    public void NewGame()
    {
        WaveMgr.Instance.currentWave = 0;
        BinaryDataMgr.Instance.NewGame();
        BeginScene();
    }
}
