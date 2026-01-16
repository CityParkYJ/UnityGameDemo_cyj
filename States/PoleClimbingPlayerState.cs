using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoleClimbingPlayerState : PlayerState
{
    //爬杆时 要吸附到杆子上面 还要能左右转

    protected float m_collisionRadius;  //杆子半径
    protected override void OnEnter(Player entity)
    {
        entity.ResetJumps();
        entity.ResetAirDash();
        entity.ResetAirSpins();
        
        entity.velocity = Vector3.zero;
        entity.pole.GetDirectionToPole(entity.transform, out m_collisionRadius);
        entity.skin.position += entity.transform.rotation * entity.stats.currentStat.poleClimbSkinOffset;  //给模型设置偏移量，在杆子上不穿模
    }

    protected override void OnExit(Player entity)
    {
        entity.skin.position -= entity.transform.rotation * entity.stats.currentStat.poleClimbSkinOffset;
    }

    protected override void OnStep(Player entity)
    {
       Vector3 poleDirection = entity.pole.GetDirectionToPole(entity.transform);  //玩家到杆子中心的朝向
       Vector3 inputDirection = entity.inputs.GetMovementDirection();
       entity.FaceDirection(poleDirection);

       //玩家现在任何水平速度的变化都是围绕着杆子进行设置的 也就是只能在杆子上左右旋转 输入的x轴方向就是A、D键
       entity.lateralVelocity =
           entity.transform.right * inputDirection.x * entity.stats.currentStat.poleClimbRotationSpeed;

       if (inputDirection.z != 0)  //如果有向上爬的输入（W、S键）
       {
           float speed = inputDirection.z > 0
               ? entity.stats.currentStat.poleClimbUpSpeed
               : -entity.stats.currentStat.poleClimbDownSpeed;
           entity.verticalVelocity = Vector3.up * speed;
       }
       else
       {
           entity.verticalVelocity = Vector3.zero;
       }
       
       //检测跳跃 ，跳跃要沿着杆子中心方向的反方向去跳，与蹬墙跳类似
       if (entity.inputs.GetJumpDown())
       {
           entity.FaceDirection(-poleDirection);
           entity.DirectionalJump(-poleDirection, entity.stats.currentStat.poleClimbJumpHeight,
               entity.stats.currentStat.poleClimbJumpDistance);
           entity.states.Change<FallPlayerState>();
       }

       if (entity.isGrounded)
       {
           entity.states.Change<IdlePlayerState>();
       }
       
       //下面计算的是杆子的最上部和最下部都有一些不能爬上去的区域
       float offset = entity.height * 0.5f + entity.center.y;
       Vector3 center = new Vector3(entity.pole.center.x, entity.transform.position.y, entity.pole.center.z);
       Vector3 position = center - poleDirection * m_collisionRadius;

       entity.transform.position = entity.pole.ClampPointToPoleHeight(position, offset);
    }

    public override void OnContact(Player entity, Collider collider)
    {
       
    }
}
