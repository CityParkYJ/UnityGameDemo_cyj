using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class RailGrindPlayerState : PlayerState
{
    protected bool m_backwards;
    protected float m_speed;
    protected float m_lastDashTime;
    
    protected override void OnEnter(Player entity)
    {
        //进入滑轨状态时，我们要算一下角色的朝向、位置等信息。 要想沿着滑轨移动，就得有方向、位置、旋转等等信息
        Evaluate(entity, out Vector3 point, out Vector3 forward, out Vector3 upward, out float t);
        //更新玩家的位置，因为进入滑轨状态了得吧玩家吸到滑轨上
        UpdatePosition(entity, point, upward);
        m_backwards = Vector3.Dot(entity.transform.forward, forward) < 0;
        //在滑轨上的速度就是取一个最大值，看是玩家速度大还是初始速度大
        m_speed = Mathf.Max(entity.lateralVelocity.magnitude, entity.stats.currentStat.minGrindInitialSpeed);
        //将player速度归零
        entity.velocity = Vector3.zero;
        //开启自定义碰撞
        entity.UseCustomCollision(entity.stats.currentStat.useCustomCollision);
    }

    protected override void OnExit(Player entity)
    {
       entity.ExitRail();  //退出滑轨
       entity.UseCustomCollision(false);  //关闭自定义碰撞
    }

    protected override void OnStep(Player entity)
    {
       entity.Jump();  //我们设置只有跳跃才能离开滑轨状态，所以必须时刻去检测玩家是否需要跳跃
       if (entity.onRails)
       {
           Evaluate(entity, out Vector3 point, out Vector3 forward, out Vector3 upward, out float t); //计算目标、方向等数据
           Vector3 direction = m_backwards ? -forward : forward; //移动方向要看玩家是否反向，反向就去反
           float factor = Vector3.Dot(Vector3.up, direction); //导轨有升高和降低，升高时要加上坡的力，降低时要加下坡的力
           float multiplier = factor <= 0
               ? entity.stats.currentStat.slopeDownwardForce
               : entity.stats.currentStat.slopeUpwardForce;

           HandleDeceleration(entity); //控制减速
           HandleDash(entity); //控制冲刺

           //如果应用上下坡的时候就加减速
           if (entity.stats.currentStat.applyGrindingSlopeFactor)
           {
               m_speed -= factor * multiplier * Time.deltaTime;
           }

           //上下坡的速度还是不能越界
           m_speed = Mathf.Clamp(m_speed, entity.stats.currentStat.minGrindSpeed,
               entity.stats.currentStat.grindTopSpeed);

           RotateOnRail(entity, forward, upward); //player在导轨上也得旋转
           entity.velocity = direction * m_speed; //应用在导轨上的速度，让玩家沿导轨以m_speed进行移动

           //如果导轨是闭环的，或者t在0~0.9范围内
           if (entity.rails.Spline.Closed || (t > 0 && t < 0.9f))
           {
               UpdatePosition(entity, point, upward);  //重新设置位置，让玩家不要掉下去了
           }
    }
       else  //不在滑轨上时就脱落
       {
           entity.states.Change<FallPlayerState>();
       }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        
    }

    //返回的参数有： 在哪个点 向前的方向 向上的方向 与最近点对应的归一化插值率
    protected virtual void Evaluate(Player player, out Vector3 point, out Vector3 forward, out Vector3 upward,
        out float t)
    {
        //首先要知道玩家在哪个导轨上，才能进入导轨状态去算点、方向等数据
        
        //起始点 是 将玩家位置转换到滑轨坐标系下的位置
        Vector3 origin = player.rails.transform.InverseTransformPoint(player.transform.position);
        //计算滑轨上面离输入点最近的点，这个获取到的点就是我们在Unity中一个一个加的那个点，同时获取到与最近点对应的归一化插值率
        SplineUtility.GetNearestPoint(player.rails.Spline, origin, out float3 nearest, out t);
        //将最近的点坐标转换到世界坐标系下
        point = player.rails.transform.TransformPoint(nearest);
        
        //向前的方向 就是 计算世界空间中Spline样条线上点t的切向量 所得的方向
        forward = Vector3.Normalize(player.rails.EvaluateTangent(t));
        //向上的方向 就是 计算世界空间中样条线上点t的向上向量 
        upward = Vector3.Normalize(player.rails.EvaluateUpVector(t));
        
        //执行完该函数后 我们拿到了玩家在滑轨上时最近的要去的点、向前的方向、向上的方向以及这个t
    }

    protected virtual void UpdatePosition(Player player,Vector3 point,Vector3 upward)
    {
        //即把player吸到轨道上面，以防穿模加一个offset
        player.transform.position = point + upward * GetDistanceToRail(player);
    }

    protected virtual float GetDistanceToRail(Player player)
    {
        //这个offset 即是 player身高的一半 + 导轨中心到边缘的距离 其实就是算player的中心点应该在哪
        return player.originHeight * 0.5f + player.stats.currentStat.grindRadiusOffset;
    }

    protected virtual void HandleDeceleration(Player player)
    {
        //如果能刹车 且 检测到玩家按了刹车键
        if (player.stats.currentStat.canGrindBrake && player.inputs.GetGrindBrake())
        {
            Debug.Log("减速");
            float decelerationDelta = player.stats.currentStat.grindBrakeDeceleration * Time.deltaTime;  //每帧刹车减多少速度
            m_speed = Mathf.MoveTowards(m_speed,0, decelerationDelta);  //减速
        }
    }

    protected virtual void HandleDash(Player player)
    {
        //如果玩家能在导轨上冲刺 且 检测到冲刺按下 且 不在冲刺冷却时间内
        if (player.stats.currentStat.canGrindDash && player.inputs.GetDashDown() &&
            Time.time >= m_lastDashTime + player.stats.currentStat.grindDashCoolDown)
        {
            m_lastDashTime = Time.time;  //重置冷却时间
            m_speed = player.stats.currentStat.grindDashForce;  //加上冲刺所得的速度
            player.playerEvents.onDashStarted?.Invoke();
        }
    }

    protected virtual void RotateOnRail(Player player, Vector3 forward, Vector3 upward)
    {
        if (forward != Vector3.zero)
        {
            //让玩家面朝forward方向，以up为旋转轴
            player.transform.rotation = Quaternion.LookRotation(m_backwards ? -forward : forward, player.transform.up);
        }
        //玩家的头顶朝向也需要根据导轨的旋转进行改变，导轨倾斜了玩家的头顶方向也要倾斜
        player.transform.rotation = Quaternion.FromToRotation(player.transform.up, upward) * player.transform.rotation;
    }
}
