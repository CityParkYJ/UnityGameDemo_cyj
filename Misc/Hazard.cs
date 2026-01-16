using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Hazard : MonoBehaviour,IEntityContact
{
    public bool isSolid;  //以后我们还可能会做液体的危险物这里选择液体还是固体
    public bool damageOnlyFromAbove;  //是否在它上方时才造成伤害
    public int damage = 1;  //伤害值
    
    protected Collider m_collider;

    protected virtual void TryToApplyDamageTo(Player player)
    {
        //因为伤害是有一定条件才能触发的，所以方法名为尝试伤害
        //如果不是一定要在它上面才能伤害 或者 玩家的垂直速度小于零且玩家在这个危险物上方 
        if (!damageOnlyFromAbove || (player.velocity.y <= 0 && player.IsPointUnderStep(m_collider.bounds.max)))
        {
            //这时候满足伤害条件了就应用伤害效果
            player.ApplyDamage(damage,transform.position);
        }
    }
    
    //在实体与它接触时
    public void OnEntityContact(Entity entity)
    {
        if (entity is Player player)  //判断entity是否是Player类型，如果是，就自动将其强制转换为Player类型并赋值给变量player
        {
           TryToApplyDamageTo(player); 
        }
    }
    
    //如果你一直站在危险物上面,也要给出伤害 
    protected void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(GameTags.Player))
        {
            //如果能获取到玩家的这个脚本，就尝试应用伤害
            if (other.TryGetComponent<Player>(out Player player))
            {
                TryToApplyDamageTo(player);
            }
        }
    }

    protected void Awake()
    {
        tag = GameTags.Hazard;
        m_collider = GetComponent<Collider>();
        m_collider.isTrigger = !isSolid;  //如果时液体那就要设置成Trigger，不要有碰撞的物理效果
    }
}
