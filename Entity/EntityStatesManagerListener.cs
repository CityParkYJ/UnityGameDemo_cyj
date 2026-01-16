using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EntityStatesManagerListener : MonoBehaviour
{
    public UnityEvent onEnter;
    public UnityEvent onExit;

    public List<string> states;
    
    protected EntityStatesManager m_manager;
    
    protected void OnEnter(Type state)
    {
        if (states.Contains(state.Name))
        {
            onEnter?.Invoke();
        }
    }

    protected void OnExit(Type state)
    {
        if (states.Contains(state.Name))
        {
            onExit?.Invoke();
        }
    }

    protected void Start()
    {
        if (m_manager == null)
        {
            m_manager = GetComponentInParent<EntityStatesManager>();
        }
        
        m_manager.events.onEnter.AddListener(OnEnter);
        m_manager.events.onExit.AddListener(OnExit);
    }
}
