using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiePlayerState : PlayerState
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
        entity.Friction();
        entity.SnapToGround();
    }

    public override void OnContact(Player entity, Collider collider)
    {
        
    }
}
