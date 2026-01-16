using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowEnemyState : EnemyState
{
    protected override void OnEnter(Enemy entity)
    {
        
    }

    protected override void OnExit(Enemy entity)
    {
        
    }

    //锁定玩家时，进行follow
    protected override void OnStep(Enemy entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        
        //算出玩家在哪个方向
        Vector3 head = entity.player.position - entity.position;
        Vector3 direction = new Vector3(head.x, 0, head.z).normalized;
        //朝着玩家方向前进
        entity.Accelerate(direction, entity.stats.currentStat.followAcceleration,
            entity.stats.currentStat.followTopSpeed);
        entity.FaceDirectionSmooth(direction);
    }

    public override void OnContact(Enemy entity, Collider collider)
    {
        
    }
}
