using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingPlatform : MonoBehaviour,IEntityContact
{
    public bool autoReset = true;
    public float fallDelay = 2f;
    public float resetDelay = 3.5f;
    public float fallGravity = 35f;
    
    public bool falling { get; protected set; }
    public bool activated { get; protected set; }
    
    protected Collider m_collider;
    protected Collider[] m_overlaps = new Collider[32];
    protected Vector3 m_initialPosition;
    
    [Header("Shake Setting")]
    public bool shake = true;
    public float shakeSpeed = 45f;
    public float shakeHeight = 0.1f;
    
    
    protected void Start()
    {
        tag = GameTags.Spring;
        m_collider = GetComponent<Collider>();
        m_initialPosition = transform.position;  //记录初始位置，掉落平台会掉下去，然后如果开启了自动恢复，就能回到原来的位置
    }

    protected virtual void Update()
    {
        //如果掉落激活了，就每帧向下掉落
        if (falling)
        {
            transform.position += Vector3.down * fallGravity * Time.deltaTime;
        }
    }

    public void OnEntityContact(Entity entity)
    {
        //与实体接触时，检测是不是player踩它了，如果是，就激活，要开始掉落了
        if (entity.IsPointUnderStep(m_collider.bounds.max) && entity is Player player)
        {
            if (!activated)
            {
                activated = true;
                StartCoroutine(Routine());
            }
        }
    }

    protected IEnumerator Routine()
    {
        //前半段协程 是让平台开始抖动
        float timer = fallDelay;
        while (timer >= 0)
        {
            if (shake && (timer <= fallDelay / 2f))
            {
                float shake = Mathf.Sin(Time.time * shakeSpeed) * shakeHeight;
                transform.position = m_initialPosition + Vector3.up * shake;
            }
            
            timer -= Time.deltaTime;
            yield return null;
        }
        
        //后半段协程 是为了等待恢复时间去恢复平台
        Fall();

        if (autoReset)
        {
            yield return new WaitForSeconds(resetDelay);
            Restart();
        }
    }

    public virtual void Fall()
    {
        falling = true;
        m_collider.isTrigger = true;
    }

    public virtual void Restart()
    {
        //重设位置和状态，恢复原来的样子
        activated = falling = false;
        transform.position = m_initialPosition;
        m_collider.isTrigger = false;
        
        OffsetPlayer();
    }

    protected virtual void OffsetPlayer()
    {
        Vector3 center = m_collider.bounds.center;
        Vector3 extents = m_collider.bounds.extents;  //包围盒边界框的范围，总是size的一半
        float maxY = m_collider.bounds.max.y;
        var overlaps = Physics.OverlapBoxNonAlloc(center, extents, m_overlaps);
        //查找与给定盒体接触 或 位于盒体内部的所有碰撞体，并将它们存储到缓冲区中
        for (int i = 0; i < overlaps; i++)
        {
            if (!m_overlaps[i].CompareTag(GameTags.Player))
            {
                continue;
            }

            float distance = maxY - m_overlaps[i].transform.position.y;  //计算一下盒体顶部与player中心点的垂直距离
            float height = m_overlaps[i].GetComponent<Player>().height;
            Vector3 offset = Vector3.up * (distance + height * 0.5f);
            m_overlaps[i].transform.position += offset;
        }
    }
}
