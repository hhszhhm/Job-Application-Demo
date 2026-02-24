using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster2 : Dragon
{
    //bool isAtking;
    bool isOnContact;
    private void Update()
    {
        //if (isAtking) return;
        agent.SetDestination(player.position);
        if (agent.remainingDistance <= 5)
        {
            //isAtking=true;
            agent.speed = moveSpeed * 1.2f;
            animator.SetBool("IsAtk", true);
            animator.SetBool("IsRun", false);
            
        }
        else
        {
            animator.SetBool("IsAtk", false);
            animator.SetBool("IsRun", true);
        }
    }
    public void RealDead()
    {
        PoolMgr.Instance.PushObj("Prefab/Monster2", gameObject);
    }
    public void Atk()
    {
        if (isOnContact)
        {
            body.Hurt(atk, transform);
        }
        //StartCoroutine(AtkCoroutine());
    }
    public void AtkSound()
    {
        PoolMgr.Instance.GetObj("Prefab/Sound/Monster2Atk");
    }
    //IEnumerator AtkCoroutine()
    //{
    //    float time = 0;
    //    Vector3 target = player.transform.position;
    //    //yield return new WaitForSeconds(1.5f);
    //    while (time < 2f)
    //    {
    //        transform.Translate((target - transform.position).normalized * 3 * moveSpeed * Time.deltaTime,Space.World);
    //        time += Time.deltaTime;
    //        yield return null;
    //    }
    //    isAtking=false;
    //    StopCoroutine(AtkCoroutine());
    //}
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            isOnContact = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            isOnContact = false;
        }
    }
}
