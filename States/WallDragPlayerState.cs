using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallDragPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        //重置所有空中只能做一次的事情
        entity.ResetAirDash();
        entity.ResetAirSpins();
        entity.ResetJumps();
        
        entity.velocity = Vector3.zero;
        Vector3 direction = entity.lastWallNormal;
        direction = new Vector3(direction.x, 0f, direction.z).normalized;
        entity.FaceDirection(direction);
        entity.skin.position += entity.transform.rotation * entity.stats.currentStat.wallDragSkinOffset;
    }

    protected override void OnExit(Player entity)
    {
       entity.skin.position -= entity.transform.rotation * entity.stats.currentStat.wallDragSkinOffset;
    }

    protected override void OnStep(Player entity)
    {
        //挂墙上时会往下溜
        entity.verticalVelocity += Vector3.down * entity.stats.currentStat.wallDragGravity * Time.deltaTime;
        if (entity.isGrounded || !entity.CapsuleCast(-entity.transform.forward, entity.radius))
        {
            entity.states.Change<IdlePlayerState>();
        }else if (entity.inputs.GetJumpDown())
        {
            if (entity.stats.currentStat.wallJumpLockMovement)
            {
                entity.inputs.LockMovementDirection();
            }
            //按规定方向跳跃
            entity.DirectionalJump(entity.transform.forward, entity.stats.currentStat.wallJumpHeight,
                entity.stats.currentStat.wallJumpDistance);
            entity.states.Change<FallPlayerState>();
        }
        
    }

    public override void OnContact(Player entity, Collider collider)
    {
       
    }
}
