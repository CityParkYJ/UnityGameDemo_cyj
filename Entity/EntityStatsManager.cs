using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityStatsManager<T> : MonoBehaviour where T : EntityStats<T>
{
    //每个实体它都有一些属性，那么这个管理类就要包含它的这些属性
    public T[] stats;
    
    public T currentStat { get; protected set; }

    //改变属性
    public virtual void Change(int to)
    {
        
    }
    
    //当前的属性默认就是数组第一个
    protected virtual void Start()
    {
        if(stats.Length > 0)
            currentStat = stats[0];
    }
}
