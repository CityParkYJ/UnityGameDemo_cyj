using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StompPlayerState : PlayerState
{
    //玩家在空中的时间
    protected float m_airTimer;
    //玩家在地面的时间
    protected float m_groundTimer;
    //玩家是否掉落
    protected bool m_falling;
    //玩家是否已经着陆
    protected bool m_landed;
    
    protected override void OnEnter(Player entity)
    {
        m_landed = m_falling = false;
        m_airTimer = m_groundTimer = 0f;
        //玩家在重击状态时，先把垂直速度设为0
        entity.velocity = Vector2.zero;
        
        entity.playerEvents.onStompStarted?.Invoke();
    }

    protected override void OnExit(Player entity)
    {
        entity.playerEvents.onStompEnding?.Invoke();
    }

    protected override void OnStep(Player entity)
    {
        //玩家没在掉落的时候（重击状态类中的掉落，不是玩家状态的掉落）
        if (!m_falling)
        {
            //空中时间增加
            m_airTimer += Time.deltaTime;
            if (m_airTimer >= entity.stats.currentStat.stompAirTime)
            {
                m_falling = true;
                entity.playerEvents.onStompFalling?.Invoke();
            }
        }
        else  //在掉落
        {
            entity.verticalVelocity += Vector3.down * entity.stats.currentStat.stompDownwardForce;
        }

        if (entity.isGrounded)
        {
            if (!m_landed)
            {
                m_landed = true;
                entity.playerEvents.onStompLanding?.Invoke();
            }

            //重击就是跳起来砸地，在空中时要给一个向下的力 在地面上时要跳起来 然后这时就是在空中了 
            if (m_groundTimer >= entity.stats.currentStat.stompGroundTime)
            {
                entity.verticalVelocity = Vector3.up * entity.stats.currentStat.stompGroundLeapHeight;
                entity.states.Change<FallPlayerState>();
            }
            else
            {
                m_groundTimer += Time.deltaTime;
            }
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        
    }
}
