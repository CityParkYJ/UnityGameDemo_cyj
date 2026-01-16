using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LedgeHangingPlayerState : PlayerState
{
    //人物挂载墙上的时候会有父对象，这里设置bool值来判断是否保留这个父对象
    protected bool m_keepParent;
    
    //“清除父对象的协程” ，我们要让player对象去开启协程，而不是这个状态开启协程
    protected Coroutine m_clearParentRoutine;

    protected const float k_clearParentDelay = 0.25f;
    
    protected override void OnEnter(Player entity)
    {
        //在进入状态时，判断 “清除父对象的协程” 是不是空的，如果不为空，就要把这个协程停止掉
        if (m_clearParentRoutine != null)
        {
            entity.StopCoroutine(m_clearParentRoutine);
        }
        
        //我们不知道人物接下来是要走了还是要接着在这个物体上爬，所以先把保留父对象设置为false
        m_keepParent = false;

        //ledgeHangingSkinOffset是一个Vector3类型的变量，值没有修改过，是（0，0，0）
        //这里将偏移量旋转到角色模型的方向来，然后给角色模型加上偏移量
        entity.skin.position += entity.transform.rotation * entity.stats.currentStat.ledgeHangingSkinOffset;
        
        entity.ResetJumps();  //挂在墙上的时候也能按下空格进行跳跃
        entity.ResetAirDash();
        entity.ResetAirSpins();
    }

    protected override void OnExit(Player entity)
    {
        //退出状态时，要进行父对象的清除，上文说要plaeyr去开启携程来清除父对象
        m_clearParentRoutine = entity.StartCoroutine(ClearParentRoutine(entity));
        //退出状态后，对模型的偏移就可以设置回去了
        entity.skin.position -= entity.transform.rotation * entity.stats.currentStat.ledgeHangingSkinOffset;
    }

    //这里已经进入了边缘攀爬的状态，也就是说我们一定是已经扒在边缘上了，我们需要向前发射球形射线和从头顶前方向发射射线检测我们扒到的这个物体
    //以保证我们时刻都扒在物体上，如果检测不到了，说明物体消失了或者其他的什么情况，那就要掉下来
    protected override void OnStep(Player entity)
    {
        //计算出球形射线的起点，player.position实际上就已经是player的中心点了，所以再加上半身高，再减去偏移量，也就是说这个点在头顶的下方
        Vector3 sideOrigin = entity.position + Vector3.up * entity.height * 0.5f +
                             Vector3.down * entity.stats.currentStat.ledgeSideHeightOffset;
        //球形射线的半径
        float rayRadius = entity.stats.currentStat.ledgeSideCollisionRadius;
        //球形射线发射的距离，角色碰撞体半径 + 设定好的距离
        float rayDistance = entity.radius + entity.stats.currentStat.ledgeSideMaxDistance;
        
        //球形射线发射完了后，即说明player前方的物体检测完了。
        //现在还需要检测纵向的物体，从头顶前方的一个位置向下发射一条射线，它要碰撞到东西才能保证我们一直挂载边缘上

        //该偏移量是 半身高 + 纵向偏移
        float ledgeTopHeightOffset = entity.height * 0.5f + entity.stats.currentStat.ledgeMaxDownwardDistance;
        //距离是 半径 + 前向偏移
        float ledgeTopMaxDistance = entity.radius + entity.stats.currentStat.ledgeMaxForwardDistance;
        //角色中心点先向上移动ledgeTopHeightOffset，这时已经离开头顶了，然后再向前移动ledgeTopMaxDistance
        Vector3 topOrigin = entity.position + Vector3.up * ledgeTopHeightOffset +
                            entity.transform.forward * ledgeTopMaxDistance;

        //这里发射球形射线和从头顶前方的这个点向下发射的射线进行检测，碰到物体返回true，反之false，sideHit和topHit就是我们拿到的碰到物体的信息
        if (Physics.SphereCast(sideOrigin, rayRadius, entity.transform.forward, out RaycastHit sideHit, rayDistance,
                entity.stats.currentStat.ledgeHangingLayer, QueryTriggerInteraction.Ignore) &&
            Physics.Raycast(topOrigin, Vector3.down, out RaycastHit topHit, entity.height,
                entity.stats.currentStat.ledgeHangingLayer, QueryTriggerInteraction.Ignore))
        {
            //都检测到了，说明我们扒在物体边缘了
            //sideForward是我们如果要扒在这个物体上时，面朝向应该在哪个方向，这里使用了球形射线与物体碰撞时的法线方向的反方向
            Vector3 sideForward = -new Vector3(sideHit.normal.x, 0, sideHit.normal.z).normalized;
            //拿到键盘输入的数据，这是为了能够在扒在物体上面的时候左右移动
            Vector3 inputDiraction = entity.inputs.GetMovementDirection();
            
            //这里需要检测左右移动时不能超过物体的边界，所以也需要发射一条射线，检测是否已经到达物体的左右边界
            //这个检测起始点就需要在发射球形射线的点基础上进行左右移动
            Vector3 ledgeSideOrigin =
                sideOrigin + entity.transform.right * Mathf.Sign(inputDiraction.x) * entity.radius;
            //角色扒在物体上时，它的position肯定是要在物体边缘下方的。因为position是角色的中心点，我们扒在物体上时，最高点是手，所以身体要下调这段距离
            float ledgeHeight = topHit.point.y - entity.height * 0.5f;

            float destinationHeight = entity.height * 0.5f + Physics.defaultContactOffset;
            Vector3 climbDestination =
                topHit.point + Vector3.up * destinationHeight + entity.transform.forward * entity.radius;

            //让player面朝攀爬的物体
            entity.FaceDirection(sideForward);

            //如果检测到我们还在物体内部，即没有到达左右边界，那就可以根据输入的数值给横向速度来改变角色的左右的位置
            if (Physics.Raycast(ledgeSideOrigin, sideForward, rayDistance, entity.stats.currentStat.ledgeHangingLayer,
                    QueryTriggerInteraction.Ignore))
            {
                entity.lateralVelocity = entity.transform.right * inputDiraction.x *
                                         entity.stats.currentStat.ledgeMovementSpeed;
            }
            else  //如果已经到达边缘了，就停下来
            {
                entity.lateralVelocity = Vector3.zero;
            }
            
            //由于位移的更改在状态更新之后，所以我们上面只改了速率，让位置更改的部分去根据速度改位置
            //
            entity.transform.position = new Vector3(sideHit.point.x, ledgeHeight, sideHit.point.z) -
                                        sideForward * entity.radius - entity.center;

            //如果检测到按下了释放按键（鼠标右键），那就让角色面朝物体反方向，并切换到掉落状态。 如果不切换到反方向，player就又会扒住，导致无法掉落。
            if (entity.inputs.GetReleaseLedgeDown())
            {
                entity.FaceDirection(-sideForward);
                entity.states.Change<FallPlayerState>();
            }else if (entity.inputs.GetJumpDown())  //如果检测到跳跃键，就跳起来
            {
                entity.Jump(entity.stats.currentStat.maxJumpHeight);
                entity.states.Change<FallPlayerState>();
            }
            //如果输入方向 z 大于0（即按了w） 且 能进行攀爬 且 头顶射线碰到的这个物体 属于 能攀爬的物体中的一种 且 这个攀爬的目标点合适
            else if (inputDiraction.z > 0 && entity.stats.currentStat.canClimbLedge &&
                     ((1 << topHit.collider.gameObject.layer) & entity.stats.currentStat.ledgeClimbingLayer) != 0 &&
                     entity.FitInPosition(climbDestination))
            {
                //Debug.Log("Test111W");
                //攀爬时父节点要保留
                m_keepParent = true;
                //切换到攀爬状态
                entity.states.Change<LedgeClimbingPlayerState>();
                entity.playerEvents.onLedgeClimbing?.Invoke();
            }
        }
        else
        {
            entity.states.Change<FallPlayerState>();
        }
    }

    public override void OnContact(Player entity, Collider collider)
    {
        
    }

    protected virtual IEnumerator ClearParentRoutine(Player player)
    {
        //如果要保留父对象，就不操作直接结束协程
        if (m_keepParent)
        {
            yield break;
        }
        
        //否则等一下就清空父对象
        yield return new WaitForSeconds(k_clearParentDelay);
        player.transform.parent = null;
    }
}
