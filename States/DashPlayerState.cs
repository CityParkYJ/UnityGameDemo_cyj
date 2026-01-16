using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashPlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        entity.verticalVelocity = Vector3.zero;
        //给玩家向前的冲刺速度
        entity.lateralVelocity = entity.transform.forward * entity.stats.currentStat.dashForce;
        entity.playerEvents.onDashStarted?.Invoke();
    }

    protected override void OnExit(Player entity)
    {
        //冲刺结束时，要将速度控制在最大速度内
        entity.lateralVelocity = Vector3.ClampMagnitude(entity.lateralVelocity, entity.stats.currentStat.topSpeed);
        entity.playerEvents.onDashEnd?.Invoke();
    }

    protected override void OnStep(Player entity)
    {
        entity.Jump();  //冲刺时检测跳跃
        if (timeSinceEntered > entity.stats.currentStat.dashDuration)
        {
            //在地面就walk，不在就fall
            if (entity.isGrounded)
            {
                entity.states.Change<WalkPlayerState>();
            }
            else
            {
                entity.states.Change<FallPlayerState>();
            }
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        entity.PushRigidbody(collider);
        entity.WallDrag(collider);
        entity.GrabPole(collider);
    }
}
