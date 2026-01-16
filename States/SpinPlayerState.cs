using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        if (!entity.isGrounded)
        {
            //在空中攻击要往上飞一下
            entity.verticalVelocity = Vector3.up * entity.stats.currentStat.airSpinUpwardForce;
        }
    }

    protected override void OnExit(Player entity)
    {
        
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        entity.AccelerateToInputDirection();
        entity.StompAttack();
        entity.AirDive();
        
        //如果进入状态的时间超过了攻击的时间，就要退出状态
        if (timeSinceEntered >= entity.stats.currentStat.spinDuration)
        {
            if (entity.isGrounded)
            {
                entity.states.Change<IdlePlayerState>();
            }
            else
            {
                entity.states.Change<FallPlayerState>();
            }
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        
    }
}
