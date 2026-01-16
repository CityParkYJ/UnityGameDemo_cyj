using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEntityContact
{
    // 实体接触时要做什么
    public void OnEntityContact(Entity entity);
}
