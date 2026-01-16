using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityStatesManager : MonoBehaviour
{
    // 声明一个状态事件，在状态变化时要调用事件
    // 目的是为了降低耦合性，与业务做分离
    public EntityStatesManagerEvents events;
}

public abstract class EntityStatesManager<T> : EntityStatesManager where T : Entity<T>
{
    
    protected List<EntityStates<T>> m_list = new List<EntityStates<T>>();
    
    protected Dictionary<Type,EntityStates<T>> m_states = new Dictionary<Type, EntityStates<T>>();
    
    public EntityStates<T> lastState { get;protected set; }  //前一个状态
    public EntityStates<T> currentState { get;protected set; }  //当前的状态

    public int lastIndex => m_list.IndexOf(lastState);  //获取最后状态的索引值
    public int index => m_list.IndexOf(currentState);  //当前状态的索引

    public T entity { get;protected set;}

    protected abstract List<EntityStates<T>> GetStatesList();
    protected virtual void InitializedStates()
    {
        m_list = GetStatesList();
        foreach (var state in m_list)
        {
            Type typeName = state.GetType();
            if (!m_states.ContainsKey(typeName))
                m_states.Add(typeName, state);
        }

        if (m_states.Count > 0)
            currentState = m_list[0];
    }

    protected virtual void InitializedEntity()
    {
        entity = GetComponent<T>();
    }

    protected void Start()
    {
        InitializedStates();
        InitializedEntity();
    }

    public virtual void Step()
    {
        if (currentState != null && Time.timeScale > 0)
            currentState.Step(entity);
    }

    public virtual void Change<TState>() where TState : EntityStates<T>
    {
        Type stateType = typeof(TState);
        if(m_states.ContainsKey(stateType))
            Change(m_states[stateType]);
    }

    protected virtual void Change(EntityStates<T> toState)
    {
        if (toState != null && Time.timeScale > 0)
        {
            if (currentState != null)
            {
                 currentState.Exit(entity);
                 events.onExit.Invoke(currentState.GetType());  //加入当前状态退出了要发送的事件
                 lastState = currentState;
            }
            currentState = toState;
            currentState.Enter(entity);
            events.onEnter.Invoke(currentState.GetType());  //加上进入当前状态要发送的事件
            events.onChange?.Invoke();  //加上状态改变要发送的事件
        }
    }
    
    //根据状态在数组中的下标进行切换
    public virtual void Change(int toState)
    {
        if (toState >= 0 && toState < m_list.Count)
        {
            Change(m_list[toState]);
        }
    }

    public virtual void OnContact(Collider other)
    {
        // 当当前状态不是空 且 没有暂停时
        if (currentState != null && Time.timeScale > 0)
        {
            currentState.OnContact(entity, other);
        }
    }
    
    //这是用来判断当前状态和传入状态是否一致的
    public virtual bool IsCurrentOfType(Type type)
    {
        if(currentState == null)
            return false;
        
        return currentState.GetType() == type;
    }

    public virtual bool ContainStateOfType(Type type)
    {
        return m_states.ContainsKey(type);
    }
}


