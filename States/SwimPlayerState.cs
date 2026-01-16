using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwimPlayerState : PlayerState
{
    //进入状态时，要将速度改成水里的速度
    protected override void OnEnter(Player entity)
    {
        entity.velocity *= entity.stats.currentStat.waterConversion;
    }

    protected override void OnExit(Player entity)
    {
      
    }

    protected override void OnStep(Player entity)
    {
        //如果在水里
        if (entity.onWater)
        {
            //获取到相机方向。 要让玩家按照在水中的系数进行移动和旋转
            Vector3 inputDirection = entity.inputs.GetMovementCameraDirection();
            entity.WaterAcceleration(inputDirection);
            entity.WaterFaceDirection(entity.lateralVelocity);
            
            //如果玩家在水面下
            if (entity.position.y < entity.water.bounds.max.y)
            {
                if (entity.isGrounded)  //触底了就不能再往下降了
                {
                    entity.verticalVelocity = Vector3.zero; 
                }
                //浮力，让玩家每帧往上浮
                entity.verticalVelocity += Vector3.up * entity.stats.currentStat.waterUpwardForce * Time.deltaTime;
            }
            else  //在水面上
            {
                entity.verticalVelocity = Vector3.zero;  //也不能再往上了
                //在水面上时 ， 检测到跳跃键按下，那就得按照水中的跳跃系数让玩家跳起来，但是脱离水面后一定是fall的状态
                if (entity.inputs.GetJumpDown())  
                {
                    entity.Jump(entity.stats.currentStat.waterJumpHeight);
                    entity.states.Change<FallPlayerState>();
                }
            }

            //如果没有触底 且 按下了潜水键
            if (!entity.isGrounded && entity.inputs.GetDive())
            {
                //给玩家施加向下的力，潜水下去
                entity.verticalVelocity += Vector3.down * entity.stats.currentStat.swimDiveForce * Time.deltaTime;
            }

            //没有移动输入了，就减速
            if (inputDirection.sqrMagnitude == 0)
            {
                entity.Decelerate(entity.stats.currentStat.swimDeceleration);
            }
        }
        else
        {
            entity.states.Change<WalkPlayerState>();
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        //在水里的时候如果顶到一些可以移动的物体，要能推动它们
        entity.PushRigidbody(collider);
    }
}
