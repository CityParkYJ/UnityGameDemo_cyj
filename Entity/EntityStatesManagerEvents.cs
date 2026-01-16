using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class EntityStatesManagerEvents 
{
    // 切换动画时的事件
    public UnityEvent onChange;
    // 进入动画时的事件
    public UnityEvent<Type> onEnter;
    // 退出动画时的事件
    public UnityEvent<Type> onExit;
}
