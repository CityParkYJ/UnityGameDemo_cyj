using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlidingPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        entity.verticalVelocity = Vector3.zero;
        entity.playerEvents.onGlidingStart?.Invoke();
    }

    protected override void OnExit(Player entity)
    {
       entity.playerEvents.onGlidingStop?.Invoke();
    }

    protected override void OnStep(Player entity)
    {
        Vector3 inputDirection = entity.inputs.GetMovementCameraDirection();
        HandleGlidingGravity(entity);  //滑翔伞状态下，要对重力进行特殊处理，要降落的慢一点
        entity.FaceDirection(entity.lateralVelocity);
        entity.Accelerate(inputDirection, entity.stats.currentStat.glidingTurningDrag,
            entity.stats.currentStat.airAcceleration, entity.stats.currentStat.topSpeed);
        entity.LedgeGrab();  //可能在空中抓到物体边缘

        if (entity.isGrounded)
        {
            entity.states.Change<IdlePlayerState>();
        }else if (!entity.inputs.GetGlide())
        {
            entity.states.Change<FallPlayerState>();
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        entity.WallDrag(collider);
        entity.GrabPole(collider);
    }

    protected virtual void HandleGlidingGravity(Player player)
    {
        //单独计算一下 垂直速度
        float yVelocity = player.verticalVelocity.y;
        yVelocity -= player.stats.currentStat.glidingGravity * Time.deltaTime;
        yVelocity = Mathf.Max(yVelocity, -player.stats.currentStat.glidingMaxFallSpeed);
        player.verticalVelocity = new Vector3(0, yVelocity, 0);
    }
}
