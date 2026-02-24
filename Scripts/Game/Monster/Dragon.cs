using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Dragon : Enemy
{
    protected NavMeshAgent agent;
    protected Transform player;
    protected Body body;
    protected override void OnEnable()
    {
        base.OnEnable();
        if (agent != null)
        {
            agent.speed=moveSpeed;
        }
        
    }
    protected override void Start()
    {
        base.Start();
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        player = SceneMgr.Instance.player.transform;
        body = player.GetComponentInChildren<Body>();
    }
    protected override void Died()
    {
        base.Died();
        animator.SetBool("Dead", true);
        EventCenter.Instance.EventTrigger("π÷ŒÔÀ¿Õˆ");
        agent.isStopped = true;
    }
}
