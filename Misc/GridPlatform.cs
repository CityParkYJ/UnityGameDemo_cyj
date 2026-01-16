using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.UI;

public class Platform : MonoBehaviour
{
    public Transform platform;  //旋转的板
    public float rotationDuration = 0.6f;  //旋转时间
    protected bool m_clockwise = true;  //正面朝上还是反面朝上

    //用来实现这个旋转过去的动画，得用协程，不然会卡住
    public virtual void Move()
    {
        StopAllCoroutines();
        StartCoroutine(MoveRoutine());
    }

    protected IEnumerator MoveRoutine()
    {
        float elapsedTime = 0f;
        Quaternion rotationFrom = platform.localRotation;
        Quaternion rotationTo = Quaternion.Euler(0,0,m_clockwise ? 180 : 0);
        m_clockwise = !m_clockwise;

        while (elapsedTime <= rotationDuration)
        {
            elapsedTime += Time.deltaTime;
            platform.localRotation = Quaternion.Lerp(rotationFrom, rotationTo, elapsedTime / rotationDuration);
            yield return null;
        }
        platform.localRotation = rotationTo;
    }
    
    protected void Start()
    {
        //根据玩家跳跃情况进行翻转，所以直接监听跳跃事件就行
        FindObjectOfType<Player>().playerEvents.onJump.AddListener(Move);
    }
}
