using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointEnemyState : EnemyState
{
    protected override void OnEnter(Enemy entity)
    {
        
    }

    protected override void OnExit(Enemy entity)
    {
        
    }

    protected override void OnStep(Enemy entity)
    {
        entity.Gravity();
        entity.SnapToGround();
        
        //if (entity.health.isEmpty) return;
        
        Vector3 destination = entity.waypoints.Current.position;  //目的地就是，当前路径点的位置
        destination = new Vector3(destination.x, entity.position.y, destination.z);  //拿到当前路径点的坐标信息 y值重设为怪物的y值 不然y值不同怎么样都到不了目的地 就卡住了 
        Vector3 head = destination - entity.position;  //前进方向（向量长度注意）
        float distance = head.magnitude;  //前进距离
        Vector3 direction = head.normalized; //前进方向的单位向量

        //当敌人 到达路径点时
        if (distance <= entity.stats.currentStat.waypointMinDistance)
        {
            //减速，换目标到下一个路径点
            entity.Decelerate();
            entity.waypoints.Next();
        }
        else
        {
            //朝着路径点前进
            entity.Accelerate(direction, entity.stats.currentStat.waypointAcceleration,
                entity.stats.currentStat.waypointTopSpeed);
            
            //若没有朝向路径点，就改变怪物朝向
            if (entity.stats.currentStat.faceWayPoint)
            {
                entity.FaceDirectionSmooth(direction);
            }
        }
    }

    public override void OnContact(Enemy entity, Collider collider)
    {
       
    }
}
