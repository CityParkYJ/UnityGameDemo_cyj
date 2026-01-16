using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityHitBox : MonoBehaviour
{
    protected Entity m_entity;
    protected Collider m_collider;

    [Header("Attack Settings")]
    public int damage = 1;
    public bool breakObjects = true;

    [Header("Rebound Settings")] 
    public bool rebound;
    public float reboundMinForce = 10f;
    public float reboundMaxForce = 25f;
    
    [Header("PushBack Settings")]
    public bool pushBack;
    public float pushBackMinMagnitude = 5f;
    public float pushBackMaxMagnitude = 10f;

    protected virtual void InitializeEntity()
    {
        if (!m_entity)
        {
            //该脚本挂载的地方不是entity本身，而是entity下的碰撞盒
            m_entity = GetComponentInParent<Entity>();
        }
    }

    protected virtual void InitializeCollider()
    {
        m_collider = GetComponent<Collider>();
        m_collider.isTrigger = true;
    }
    
    protected void Start()
    {
        InitializeEntity();
        InitializeCollider();
    }

    protected virtual void HandleEntityAttack(Entity target)
    {
        // if (target is Enemy enemy)
        // {
        //     enemy. ApplyDamage(damage,transform.position);  
        // }
        // else
        // {
        //     Debug.Log("HitBox hit is not enemy");
        // }
        
        target.ApplyDamage(damage,transform.position);
    }

    protected virtual void HandleRebound()
    {
        //如果能反弹
        if (rebound)
        {
            float force = -m_entity.velocity.y;  //反弹力
            force = Mathf.Clamp(force, reboundMinForce, reboundMaxForce);
            
            //给自身施加反弹力
            m_entity.verticalVelocity = Vector3.up * force;
        }
    }

    protected virtual void HandlePushBack()
    {
        if (pushBack)
        {
            //给自身施加推开的力
            float force = -m_entity.lateralVelocity.magnitude;
            force = Mathf.Clamp(force, pushBackMinMagnitude, pushBackMaxMagnitude);
            m_entity.lateralVelocity = -transform.forward * force;
        }
    }
    
    protected virtual void HandleBreakableObject(Breakable breakable)
    {
        //如果能打破物品
        if (breakObjects)
        {
            breakable.Break();
        }
    }
    
    protected virtual void HandleCollision(Collider other)
    {
        //如果打到的实体不是自身
        if (other != m_entity.controller)
        {
            //拿到这个实体的对象
            if (other.TryGetComponent(out Entity target))
            { 
                //攻击
                HandleEntityAttack(target);
                
                HandleRebound();
                HandlePushBack();
            }
            else if (other.TryGetComponent(out Breakable breakable))
            {
                HandleBreakableObject(breakable);
            }
        }
    }

    //自定义碰撞
    protected virtual void HandleCustomCollision(Collider other)
    {
        
    }
    
    //当发生碰撞时。 即攻击碰撞盒碰到实体了
    protected void OnTriggerEnter(Collider other)
    {
        //处理碰撞
        HandleCollision(other);
        HandleCustomCollision(other);
    }
}
