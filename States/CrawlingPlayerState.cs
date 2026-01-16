using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrawlingPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        entity.ResizeCollider(entity.stats.currentStat.crouchHeight);
    }

    protected override void OnExit(Player entity)
    {
        entity.ResizeCollider(entity.originHeight);
    }

    protected override void OnStep(Player entity)
    {
       entity.Gravity();
       entity.SnapToGround();
       entity.Fall();
       if (entity.canStandUp)
       {
           entity.Jump();
       }
       
       //与蹲伏不一样的输入方向
       Vector3 inputDirection = entity.inputs.GetMovementCameraDirection();

       if (entity.inputs.GetCrouchAnCrawl() || !entity.canStandUp)
       {
           if (inputDirection.sqrMagnitude > 0)  //若输入有效
           {
               entity.CrawlingAccelerate(inputDirection);
               entity.FaceDirectionSmooth(entity.lateralVelocity);
           }
           else  //无效就减速
           {
               entity.Decelerate(entity.stats.currentStat.crawlingFriction);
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
