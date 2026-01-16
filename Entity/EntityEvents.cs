using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class EntityEvents
{
    public UnityEvent onGroundEnter;
    public UnityEvent onGroundExit;
    public UnityEvent onRailEnter;
    public UnityEvent onRailExit;
}
