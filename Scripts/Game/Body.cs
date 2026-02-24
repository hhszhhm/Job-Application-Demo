using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;
using Cinemachine;
using UnityEngine;

public class Body : MonoBehaviour
{
    //特效
    public Transform muzzle;
    //IK
    public int angle;
    public int angle2;
    bool isAim;
    //瞄准目标点
    Vector3 aimTarget;
    //朝向
    Vector3 dirc;
    //视角
    public int rotateSpeed = 0;
    public int moveRotateSpeed;
    public int aimRotateSpeed;
    public Transform targetFollow;
    public Transform targetFollowVertical;
    [SerializeField] private CinemachineVirtualCamera aimVirtualCamera;
    [SerializeField] private CinemachineVirtualCamera followVirtualCamera;
    float horizontalRotation = 0;
    float verticalRotation = 0;
    //属性相关
    PlayerInfo playerInfoClone;
    public bool isHit;
    public int atk=10;
    //中心射线
    Ray centerRay;
    public RaycastHit[] hits;
    //UI
    public PanelGame panelGame;
    //准星
    bool isExpand;

    Animator animator;
    public bool isAttacking = false;
    bool isRisingGun;
    //float totalXRotation = 0f;
    //public float rotationLimit = 20f;
    void Start()
    {
        UpdateSetData();
        animator = GetComponent<Animator>();
        playerInfoClone=BinaryDataMgr.Instance.playerInfoClone;
        EventCenter.Instance.AddEventListener("视角", (float[] v) =>
        {
            horizontalRotation += v[0] * rotateSpeed * Time.deltaTime;
            targetFollow.rotation = Quaternion.Euler(0, horizontalRotation, 0);
            //targetFollow.rotation *= Quaternion.AngleAxis(v[0] * rotateSpeed* Time.deltaTime, Vector3.up);
            float rotationAngle = -v[1] * rotateSpeed * Time.deltaTime;
            verticalRotation = Mathf.Clamp(verticalRotation + rotationAngle, -15, 30);
            targetFollowVertical.localRotation = Quaternion.Euler(verticalRotation, 0, 0);

            //if(isAim)
            //{
            //    float newTotalRotation = totalXRotation + rotationAngle;
            //    newTotalRotation = Mathf.Clamp(newTotalRotation, -rotationLimit, rotationLimit);
            //    float actualRotation = newTotalRotation - totalXRotation;
            //    if (Mathf.Abs(actualRotation) > 0.01f)
            //    {
            //        targetFollow.RotateAround(transform.position, transform.right, actualRotation);
            //        totalXRotation = newTotalRotation;
            //    }
            //}
            
        });
        EventCenter.Instance.AddEventListener("瞄准", (bool v) =>
        {
            if (v)
            {
                if(!isRisingGun)
                {
                    PoolMgr.Instance.GetObj("Prefab/Sound/RiseGun");
                    isRisingGun = true;
                }
                aimVirtualCamera.gameObject.SetActive(true);
                var aim = aimVirtualCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
                aim.CameraSide = BinaryDataMgr.Instance.setData.leftOrRight ? 1 : 0;
                animator.SetLayerWeight(animator.GetLayerIndex("Aim"), 1);
                isAim = true;
                rotateSpeed = aimRotateSpeed;
            }
            else
            {
                isRisingGun = false;
                aimVirtualCamera.gameObject.SetActive(false);
                animator.SetLayerWeight(animator.GetLayerIndex("Aim"), 0);
                isAim = false;
                rotateSpeed = moveRotateSpeed;
                animator.SetLayerWeight(animator.GetLayerIndex("AimFire"), 0);
            }
        });
        EventCenter.Instance.AddEventListener("攻击", (bool value) =>
        {
            if (value)
            {
                animator.SetLayerWeight(animator.GetLayerIndex("AimFire"), 1);
                if (!isAttacking)
                {
                    animator.SetTrigger("Fire");
                    isAttacking = true;
                    GameObject muzzleFlash = PoolMgr.Instance.GetObj("Prefab/VFX/vfx_MuzzleFlash");
                    muzzleFlash.transform.position=muzzle.position;
                    muzzleFlash.transform.rotation=muzzle.rotation;
                }
                if (centerRay.Equals(default(Ray))) return;
                hits = new RaycastHit[(int)(1+(playerInfoClone.pierce>=0? playerInfoClone.pierce:0))];
                if (Physics.RaycastNonAlloc(centerRay, hits, playerInfoClone.range, 1<<LayerMask.NameToLayer("Monster")) != 0)
                {
                    isHit = true;
                    if (panelGame != null)
                    {
                        panelGame.HitMonster(isExpand);
                    }
                }
                else
                {
                    panelGame.MissMonster(value);
                    isHit=false;
                }
            }
            else
            {
                panelGame.MissMonster(value);
            }
        });
    }
    void Update()
    {
        if (isAim)
        {
            AimRotate();
        }
    }
    
    public void Move(float moveSpeed,Vector3 moveDir)
    {
        animator.SetFloat("Speed", moveSpeed);
        if (moveDir.magnitude > 0.1f)
        {
            if (!isAim)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir), Time.deltaTime * 2);
            }
        }
    }
    void AimRotate()
    {
        CameraState state = aimVirtualCamera.State;
        centerRay = new Ray(state.FinalPosition, state.FinalOrientation * Vector3.forward);
        aimTarget = centerRay.GetPoint(50);
        dirc = aimTarget - transform.position;
        //dirc.y = 0;
        Vector3 redirc = new Vector3(dirc.x, 0, dirc.z);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(redirc), Time.deltaTime * 200);
        //player.rotation=Quaternion.Slerp(player.rotation,Quaternion.LookRotation(new Vector3(dirc.y, 0,0)), Time.deltaTime * 200);
    }
    private void OnAnimatorIK(int layIndex)
    {
        if (isAim)
        {
            animator.SetLookAtWeight(1, 0.5f, 1);
            dirc = aimTarget - transform.position;
            Ray ray = new Ray(transform.position, Quaternion.AngleAxis(angle, Vector3.up) * dirc);
            animator.SetLookAtPosition(ray.GetPoint(50));

            //animator.SetIKRotation(AvatarIKGoal., Quaternion.LookRotation(dirc));
            //animator.SetIKRotationWeight(AvatarIKGoal.Spine, 1.0f);
            //GameObject.CreatePrimitive(PrimitiveType.Cube).transform.position = aimTarget;
            //animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 1);
            //animator.SetIKRotation(AvatarIKGoal.RightHand, Quaternion.LookRotation(dirc));
        }
    }
    #region 准星
    public void CrosshairExpand()
    {
        isExpand = true;
    }
    public void CrosshairRecover()
    { isExpand = false; }
    #endregion
    //更新设置数据
    public void UpdateSetData()
    {
        var follow = followVirtualCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
        bool leftOrRight = BinaryDataMgr.Instance.setData.leftOrRight;
        follow.CameraSide = leftOrRight ? 1 : 0;
        moveRotateSpeed = BinaryDataMgr.Instance.setData.moveRotateSpeed;
        aimRotateSpeed = BinaryDataMgr.Instance.setData.aimRotateSpeed;
        rotateSpeed = moveRotateSpeed;
    }
    public void Hurt(float atk,Transform monster)
    {
        panelGame.tempHp-=atk * (1 - playerInfoClone.def / (playerInfoClone.def + 20));
        Debug.Log("受伤" + atk * (1 - playerInfoClone.def / (playerInfoClone.def + 20)));
        if (BinaryDataMgr.Instance.propEffectData.hurtReboundDefNum)
        {
            Enemy enemy=monster.GetComponent<Enemy>();
            enemy.Hit(monster.position, new List<float> { BinaryDataMgr.Instance.playerInfoClone.def * 10 }, 
                new List<HitType>{HitType.Def});
            panelGame.ProcessDamage(Mathf.CeilToInt(BinaryDataMgr.Instance.playerInfoClone.def * 10));
            playerInfoClone.damage += (int)BinaryDataMgr.Instance.playerInfoClone.def * 10;
        }
    }
    public void Walk()
    {
        PoolMgr.Instance.GetObj("Prefab/Sound/PlayerWalk");
    }
}
