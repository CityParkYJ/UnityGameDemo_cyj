using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyStateManager : EntityStatesManager<Enemy>
{
    [ClassTypeName(typeof(EnemyState))]
    public string[] states;
    
    protected override List<EntityStates<Enemy>> GetStatesList()
    {
        return EnemyState.CreateListFromStringArray(states);
    }
}
