using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdlePlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        
    }

    protected override void OnExit(Player entity)
    {
        
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.Fall();
        entity.Jump();
        entity.Spin();
        entity.SnapToGround();
        entity.PickAndThrow();
        entity.RegularSlopeFactor();  //这一步是为了 站在斜坡上能受到坡度的影响
        
        entity.Friction();
        Debug.Log("test:idlePlayerState");
        var inputDirection = entity.inputs.GetMovementDirection();

        if (inputDirection.sqrMagnitude > 0 || entity.lateralVelocity.sqrMagnitude > 0)
        {
            entity.states.Change<WalkPlayerState>();
        }else if (entity.inputs.GetCrouchAnCrawl())
        {
            entity.states.Change<CrouchPlayerState>();
        }
    }
    
    public override void OnContact(Player entity, Collider collider)
    {
        
    }
}
