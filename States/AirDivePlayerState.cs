using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirDivePlayerState : PlayerState
{
    protected override void OnEnter(Player entity)
    {
        entity.velocity = Vector2.zero;
        entity.lateralVelocity = entity.transform.forward * entity.stats.currentStat.airDiveForwardForce;
    }

    protected override void OnExit(Player entity)
    {
       
    }

    protected override void OnStep(Player entity)
    {
        entity.Gravity();
        entity.Jump();
        if (entity.stats.currentStat.applyDiveSlopeFacotr)
        {
            //计算斜坡滑行
            entity.SlopeFactor(entity.stats.currentStat.slopeUpwardForce, entity.stats.currentStat.slopeDownwardForce);
        }

        entity.FaceDirection(entity.lateralVelocity);  //设置玩家朝向为行进的方向
        if (entity.isGrounded)
        {
            Vector3 inputDirection = entity.inputs.GetMovementCameraDirection();
            Vector3 localInputDirection = entity.transform.InverseTransformDirection(inputDirection);
            float rotation = localInputDirection.x * entity.stats.currentStat.airDiveRotatiomSpeed;
            entity.lateralVelocity = Quaternion.Euler(0, rotation, 0) * entity.lateralVelocity;
            //总的就是要把方向旋转到输入方向去

            if (entity.OnSlopingGround())  //如果在坡上
            {
                entity.Decelerate(entity.stats.currentStat.airDiveSlopeFriction);
            }
            else
            {
                entity.Decelerate(entity.stats.currentStat.airDiveFriction);
                if (entity.lateralVelocity.sqrMagnitude == 0)
                {
                    entity.verticalVelocity = Vector3.up * entity.stats.currentStat.airDiveGroundLeapHeight;
                    entity.states.Change<FallPlayerState>();
                }
            }
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        if (!entity.isGrounded)
        {
            entity.WallDrag(collider);
            entity.GrabPole(collider);
        }
    }
}
