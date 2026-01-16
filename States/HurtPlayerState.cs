using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurtPlayerState : PlayerState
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

        if (entity.isGrounded && (entity.verticalVelocity.y <= 0))
        {
            if (entity.health.currentHealth > 0)
            {
                entity.states.Change<IdlePlayerState>();
            }
            else
            {
                entity.states.Change<DiePlayerState>();
            }
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        
    }
}
