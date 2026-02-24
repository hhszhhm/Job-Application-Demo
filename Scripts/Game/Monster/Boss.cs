using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : Dragon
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
        Collider[] colliders;
        colliders = Physics.OverlapCapsule(transform.position + Vector3.up, transform.position + Vector3.up,
                                                1, 1 << LayerMask.NameToLayer("Player"));
        if (colliders != null && colliders.Length > 0)
            colliders[0].GetComponentInChildren<Body>().Hurt(atk, transform);
    }
    public void RealDead()
    {
        EventCenter.Instance.EventTrigger("Boss死亡");
        PoolMgr.Instance.PushObj("Prefab/Boss", gameObject);
    }

    //void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.yellow;

    //    Vector3 bottomPoint = transform.position + transform.forward+Vector3.up * 1.5f;
    //    Vector3 topPoint = transform.position + Vector3.up*1.5f;

    //    // 绘制胶囊体线框
    //    DrawWireCapsule(bottomPoint, topPoint, 1.5f);
    //}

    //// 绘制胶囊体Gizmo的辅助方法
    //void DrawWireCapsule(Vector3 point0, Vector3 point1, float radius)
    //{
    //    Vector3 direction = (point1 - point0).normalized;
    //    float height = Vector3.Distance(point0, point1) + radius * 2;

    //    // 绘制中间圆柱体
    //    Gizmos.DrawLine(point0, point1);

    //    // 绘制两端的半球
    //    DrawWireHemisphere(point0, -direction, radius);
    //    DrawWireHemisphere(point1, direction, radius);
    //}

    //void DrawWireHemisphere(Vector3 center, Vector3 direction, float radius)
    //{
    //    // 简化的半球绘制
    //    Gizmos.DrawWireSphere(center, radius);
    //}
}
