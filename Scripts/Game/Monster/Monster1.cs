using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster1 : Dragon
{
    private void Update()
    {
        agent.SetDestination(player.position);
        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            Vector3 dirc = player.position - transform.position;
            dirc.y = 0;
            transform.rotation = Quaternion.LookRotation(dirc);
            animator.SetBool("IsAtk", true);
            animator.SetBool("IsRun", false);
        }
        else
        {
            animator.SetBool("IsAtk", false);
            animator.SetBool("IsRun", true);
        }
    }
    public void Atk()
    {
        PoolMgr.Instance.GetObj("Prefab/Sound/Monster1Atk");
        Collider[] colliders;
        colliders = Physics.OverlapCapsule(transform.position + Vector3.up, transform.position + Vector3.up,
                                                1, 1 << LayerMask.NameToLayer("Player"));
        if (colliders != null && colliders.Length > 0) 
            colliders[0].GetComponentInChildren<Body>().Hurt(atk,transform);
    }
    public void RealDead()
    {
        PoolMgr.Instance.PushObj("Prefab/Monster1", gameObject);
    }

    
}
