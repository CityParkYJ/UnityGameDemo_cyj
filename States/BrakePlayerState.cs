using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrakePlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        
    }

    protected override void OnExit(Player entity)
    {
        
    }

    protected override void OnStep(Player entity)
    {
        Vector3 inputDirection = entity.inputs.GetMovementCameraDirection();  //当前输入方向
        
        //当目前输入方向与角色面朝向相反时 且 按下跳跃键
        if (entity.stats.currentStat.canBackflip && Vector3.Dot(inputDirection, entity.transform.forward) < 0 &&
            entity.inputs.GetJumpDown())
        {
            //backflip后空翻
            entity.Backflip(entity.stats.currentStat.backflipBackwardTurnForce);
        }
        else  //否则就是刹车状态的检测
        {
            entity.SnapToGround();
            entity.Gravity();
            entity.Fall();
            entity.Jump();
        
            //我们按了反方向的键要制动了，这就是制动的函数
            entity.Decelerate();
            // 当侧向速度为0的时候，我们要切换到idle的状态，毕竟你都停下来了，总不能一直是刹车的动作
            if (entity.lateralVelocity.magnitude == 0)
            {
                entity.states.Change<IdlePlayerState>();
            }   
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        
    }
}
