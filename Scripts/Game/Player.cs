using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Body body;
    //移动相关
    PlayerInfo playerInfoClone;
    
    Vector2 movement;
    CharacterController controller;
    public Transform camera_main;

    public float gravity = -9.81f;
    float verticalVelocity = 0;
    void Start()
    {
        #region 角色移动
        playerInfoClone = BinaryDataMgr.Instance.playerInfoClone;
        controller = GetComponent<CharacterController>();
        EventCenter.Instance.AddEventListener("移动", (float[] v) =>
        {
            movement.y = v[0];
            movement.x = v[1];
            //HandleMovement(movement);
            FreeMove(movement);

        });
        #endregion
    }
    void FreeMove(Vector2 input)
    {
        Vector3 reCamera_mainForward = new Vector3(camera_main.forward.x, 0, camera_main.forward.z);
        Vector3 reCamera_mainRight=new Vector3(camera_main.right.x,0,camera_main.right.z);
        Vector3 moveDir = (input.y * reCamera_mainForward + input.x * reCamera_mainRight).normalized;
        body.Move(moveDir.magnitude * playerInfoClone.moveSpeed, moveDir);
        if(controller.isGrounded)
            verticalVelocity = -0.1f;
        else
            verticalVelocity += gravity * Time.deltaTime;
        moveDir.y = verticalVelocity;
        controller.Move(moveDir * playerInfoClone.moveSpeed * Time.deltaTime);
    }
}
