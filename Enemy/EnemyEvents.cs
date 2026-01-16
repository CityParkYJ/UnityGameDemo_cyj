using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class EnemyEvents
{
    public UnityEvent onPlayerSpotted;  //发现玩家时
    public UnityEvent onPlayerScaped;  //玩家从敌人视野范围内逃离时
    public UnityEvent onPlayerContact;
    public UnityEvent onDamage;
    public UnityEvent onDie;
    public UnityEvent onRevive;
}
