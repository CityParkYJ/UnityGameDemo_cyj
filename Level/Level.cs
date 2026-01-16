using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : Singleton<Level>
{
    // 通过Level来获取player
    protected Player m_player;

    public Player player
    {
        get
        {
            if (m_player == null)
            {
                m_player = FindObjectOfType<Player>();
            }
            return m_player;
        }
    }
}
