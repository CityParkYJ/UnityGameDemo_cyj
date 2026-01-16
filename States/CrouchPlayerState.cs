using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrouchPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        Debug.Log("Start Crouch");
        //蹲伏时，人物的碰撞体高度需要降低
        entity.ResizeCollider(entity.stats.currentStat.crouchHeight);
    }

    protected override void OnExit(Player entity)
    {
        Debug.Log("End Crouch");
       //退出时要恢复
       entity.ResizeCollider(entity.originHeight);
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        entity.Fall();
        entity.Decelerate(entity.stats.currentStat.crouchFriction);  //走路的时候蹲下来了就是减速
        
        //获取输入方向
        Vector3 inputDirection = entity.inputs.GetMovementDirection();
        if (entity.inputs.GetCrouchAnCrawl() || !entity.canStandUp)
        {
            if (inputDirection.sqrMagnitude > 0 && !entity.holding)
            {
                if (entity.lateralVelocity.sqrMagnitude == 0)
                {
                    entity.states.Change<CrawlingPlayerState>();
                }
            }else if (entity.inputs.GetJumpDown())
            {
                //蹲下时按下跳跃键可以后空翻，只是跳起来的高度比站着跳低
                entity.Backflip(entity.stats.currentStat.backflipBackwardForce);
            }
        }
        else
        {
            entity.states.Change<IdlePlayerState>();
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
       
    }
}
