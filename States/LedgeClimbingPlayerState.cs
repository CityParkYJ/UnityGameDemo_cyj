using System.Collections;
using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;
using UnityEngine;

public class LedgeClimbingPlayerState : PlayerState
{
    //攀爬状态要靠这个协程去实现
    protected IEnumerator m_routine;
    
    protected override void OnEnter(Player entity)
    {
        //进入攀爬状态时，开启协程
        m_routine = SetPositionRoutine(entity);
        entity.StartCoroutine(m_routine);
    }

    protected override void OnExit(Player entity)
    {
       // 退出攀爬状态时，将skin重设到player下，并关闭协程
       entity.ResetSkinParent();
       entity.StopCoroutine(m_routine);
    }

    protected override void OnStep(Player entity)
    {
      
    }

    public override void OnContact(Player entity, Collider collider)
    {
     
    }

    protected virtual IEnumerator SetPositionRoutine(Player player)
    {
        float elapsedTime = 0f;  //动作的时间
        float totalDuration = player.stats.currentStat.ledgeClimbingDuration;  //动作持续多久
        float halfDuration = totalDuration / 2;  //攀爬动作分了两段，一段是先向上移动，然后到达一定高度再向前移动，模拟双手使劲撑起来再爬上台阶的动作
        Vector3 initialPosition = player.transform.localPosition;  //角色的初始位置
        
        //角色的目标垂直位置，即第一段位移向上移动的目标点
        Vector3 targetVerticalPosition =
            player.transform.position + Vector3.up * (player.height + Physics.defaultContactOffset);

        //角色的侧向位置，即第二段位移向前移动的目标点
        Vector3 targetLateralPosition = targetVerticalPosition + player.transform.forward * player.radius * 2f;
        
        //如果角色的父对象不为空，则要转换一下坐标点，以免在不同的local下发生错误
        if (player.transform.parent != null)
        {
            targetVerticalPosition = player.transform.parent.InverseTransformPoint(targetVerticalPosition);
            targetLateralPosition = player.transform.parent.InverseTransformPoint(targetLateralPosition);
        }
        //将模型的父类设置为台阶
        player.SetSkinParent(player.transform.parent);
        //将模型的位置及方向设置为 朝向攀爬台阶面的方向的位置
        player.skin.position += player.transform.rotation * player.stats.currentStat.ledgeClimbingSkinOffset; 
        
        //第一段位移
        while (elapsedTime <= halfDuration)
        {
            elapsedTime += Time.deltaTime;
            //插值，向上移动
            player.transform.localPosition = Vector3.Lerp(initialPosition,targetVerticalPosition, elapsedTime / halfDuration);
            yield return null;
        }

        //到达预定高度
        elapsedTime = 0;
        player.transform.localPosition = targetVerticalPosition;
        
        //第二段位移
        while (elapsedTime <= halfDuration)
        {
            elapsedTime += Time.deltaTime;
            //插值，向前移动
            player.transform.localPosition = Vector3.Lerp(targetVerticalPosition, targetLateralPosition, elapsedTime / halfDuration);
            yield return null;
        }

        player.transform.localPosition = targetLateralPosition;  //到达预定目标点，攀爬结束
        player.states.Change<IdlePlayerState>();
    }
}
