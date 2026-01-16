using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackflipPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        //后空翻也算是一种特殊的跳，所以后空翻之后设置不能连跳，将跳跃次数设置为1
        entity.SetJumps(1);
        entity.playerEvents.onJump?.Invoke();

        if (entity.stats.currentStat.backflipLockMovement)  //进入后空翻状态，锁定位移操作
        {
            entity.inputs.LockMovementDirection();
        }
    }

    protected override void OnExit(Player entity)
    {
        
    }

    protected override void OnStep(Player entity)
    {
        //Debug.Log("后空翻速度： verticalSpeed: " + entity.verticalVelocity + "  lateralSpeed: " + entity.lateralVelocity);
        //后空翻时受重力影响，同时要进行后空翻自己的位移
        entity.Gravity(entity.stats.currentStat.backflipGravity);
        entity.BackflipAcceleration();

        //Debug.Log("isGrounded: " + entity.isGrounded);
        if (entity.isGrounded)  //如果落地了，就站好
        {
            //Debug.Log("已落地");
            entity.lateralVelocity = Vector3.zero;
            entity.states.Change<IdlePlayerState>();
        }else if (entity.verticalVelocity.y < 0)  //如果没落地，还在下落，就可以触发连招
        {
            entity.Spin();
            entity.StompAttack();
            entity.AirDive();
            entity.Glide();
        }
        
    }

    public override void OnContact(Player entity, Collider collider)
    {
        entity.PushRigidbody(collider);  //后空翻碰到东西看看能不能给推开
        entity.WallDrag(collider);
        entity.GrabPole(collider);
    }
}
