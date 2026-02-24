using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationAtk : StateMachineBehaviour
{
    Body body;
    PlayerInfo playerInfoClone;
    float damage = 0;
    PropEffectData effectData;
    List<float> damages=new List<float>();
    List<HitType> hitTypes = new List<HitType>();
    PanelGame panelGame;
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PoolMgr.Instance.GetObj("Prefab/Sound/Shot");
        damage = 0;
        damages=new List<float>();
        hitTypes = new List<HitType>();
        playerInfoClone = BinaryDataMgr.Instance.playerInfoClone;
        effectData=BinaryDataMgr.Instance.propEffectData;
        animator.SetFloat("atkSpeed", playerInfoClone.atkSpeed);
        body = animator.gameObject.GetComponent<Body>();

        RaycastHit[] hits = body.hits;
        if(!body.isHit ) return;
        //ÊÇ·ñ±©»÷
        bool isCritical = Random.Range(0.01f, 100f) <= playerInfoClone.critical;
        float damage1 = isCritical ? playerInfoClone.atk * playerInfoClone.criticalPercent / 100f : playerInfoClone.atk;
        damages.Add(damage1);
        hitTypes.Add(isCritical ? HitType.Critical : HitType.Normal);
        //ÊÇ·ñ¸½´øÉúÃüÖµ
        if (effectData.atkWithHpNum)
        {
            float damage3=0.5f*playerInfoClone.hp;
            damages.Add(damage3);
            hitTypes.Add(HitType.Hp);
        }
        //ÊÇ·ñ¸½´ø×ÆÉÕ
        if(effectData.atkWithBurning&& playerInfoClone.specialDamage>0)
        {
            float damage4=playerInfoClone.specialDamage;
            damages.Add(damage4);
            hitTypes.Add(HitType.Burning);
        }
        //ÊÇ·ñ¸½´ø±ù¶³
        if(effectData.atkWithIce && playerInfoClone.specialDamage > 0)
        {
            float damage5=playerInfoClone.specialDamage;
            damages.Add(damage5);
            hitTypes.Add(HitType.Ice);
        }
        //»÷ÍË¾àÀë
        if (playerInfoClone.repel > 0)
        {
            float damage6=playerInfoClone.repel;
            damages.Add(damage6);
            hitTypes.Add(HitType.Repal);
        }
        
        for (int i = 0; i < hits.Length; i++)
        {
            if (i==0 && hits[0].collider !=null)
            {
                Enemy monster = hits[0].collider.GetComponent<Enemy>();
                //ÊÇ·ñ¸½´øÒÆËÙ²îÉËº¦
                if (effectData.atkWithSpeedDifferenceNum)
                {
                    float damage2 = 100*Mathf.Abs(playerInfoClone.moveSpeed -monster.moveSpeed);
                    damages.Add(damage2);
                    hitTypes.Add(HitType.MoveSpeed);
                }
                monster.Hit(hits[0].point, damages,hitTypes);
            }
            else if(hits[i].collider != null)
            {
                Enemy monster = hits[i].collider.GetComponent<Enemy>();
                if(effectData.canPierceDamageCritical&& playerInfoClone.pierceDamage>0)
                {
                    monster.Hit(hits[i].point, new List<float> { damage1 * playerInfoClone.pierceDamage / 100f },
                        new List<HitType> { isCritical ? HitType.PierceCritical : HitType.Pierce });
                    damage += damage1 * playerInfoClone.pierceDamage / 100f;
                }

                else if(playerInfoClone.pierceDamage > 0)
                {
                    monster.Hit(hits[i].point, new List<float> { playerInfoClone.atk * playerInfoClone.pierceDamage / 100f },
                        new List<HitType> { HitType.Pierce });
                    damage += playerInfoClone.atk * playerInfoClone.pierceDamage / 100f;
                }
                    
            }
        }
        for (int i = 0;i<damages.Count;i++)
        {
            damage += damages[i];
        }
        body.panelGame.ProcessDamage(Mathf.CeilToInt(damage));
        playerInfoClone.damage += (int)damage;
        //ÎüÑª
        panelGame = UIManager.Instance.GetPanel<PanelGame>("PanelGame");
        if(panelGame.tempHp>=playerInfoClone.hp) return;
        if (Random.Range(0,100)<playerInfoClone.absorbProbability)
        {
            
            if (effectData.absorbStrengthAccordingtoHp)
            {
                panelGame.tempHp += effectData.canAbsorbStrengthCritical ?
                            playerInfoClone.hp * 0.2f * playerInfoClone.criticalPercent / 100f : playerInfoClone.hp * 0.2f;
            }
            else if(playerInfoClone.absorbStrength>0)
            {
                panelGame.tempHp += effectData.canAbsorbStrengthCritical ?
                                    damage * playerInfoClone.absorbStrength * playerInfoClone.criticalPercent / 100f :
                                    damage * playerInfoClone.absorbStrength;
            }        
        }
    }
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        body.isAttacking = false;
    }
}
