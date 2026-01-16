using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

//各种实体会有状态
public abstract class EntityStates<T> where T:Entity<T>
{
    //实体总是有状态的，那就会有进入状态，退出状态，和在某个状态中
    public UnityEvent onEnter;
    public UnityEvent onExit;

    //设置一个进入某状态后的时间，比如人物冲刺时就需要计时
    public float timeSinceEntered { get; protected set; }
    
    public void Enter(T entity)
    {
        timeSinceEntered = 0f;
        onEnter?.Invoke();  //当进入状态时，如果有委托事件那就调用
        OnEnter(entity);  //进入状态
    }

    public void Exit(T entity)
    {
        onExit?.Invoke();
        OnExit(entity);
    }

    //在状态中
    public void Step(T entity)  
    {
        timeSinceEntered += Time.deltaTime;
        OnStep(entity);
    }
    
    protected abstract void OnEnter(T entity);
    protected abstract void OnExit(T entity);
    protected abstract void OnStep(T entity);
    public abstract void OnContact(T entity, Collider collider);

    
    protected static EntityStates<T> CreateFromString(string typeName)
    {
        return Activator.CreateInstance(Type.GetType(typeName)) as EntityStates<T>;
    }

    public static List<EntityStates<T>> CreateListFromStringArray(string[] array)
    {
        List<EntityStates<T>> list = new List<EntityStates<T>>();

        foreach (string type in array)
        {
            list.Add(CreateFromString(type));
        }
        return list;
    }
}
