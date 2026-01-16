using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

//每一关只可能有一个计分器，所以是单例
public class LevelScore : Singleton<LevelScore>
{
    // 是否停止计时的属性，暂停的时候计时要暂停
    public bool stopTime { get; set; } = true;
    //金币数量属性
    protected int m_coins;
    //星星数量属性
    protected bool[] m_stars = new bool[GameLevel.StarsPerLevel];

    protected float m_time;

    protected Game m_game;
    protected GameLevel m_level;

    //状态改变时的事件
    public UnityEvent<int> OnCoinsSet;
    public UnityEvent<bool[]> OnStarsSet;

    //进入关卡后才会装载LoadScore，我们要通过这里面的监听改变数据，
    //所以一定要等到LevelScore装载后才能用，那就需要事件来通知其他地方这里是否装载完毕了
    public UnityEvent OnScoreLoaded;

    //获取金币 改变金币数量. 改变金币数量时会发生一些事件(比如UI显示的数量改变),所以要发送事件 
    public int coins
    {
        get { return m_coins; }
        set
        {
            m_coins = value;
            OnCoinsSet?.Invoke(m_coins);
        }
    }

    public bool[] stars
    {
        get { return m_stars.Clone() as bool[]; }
    }

    public float time { get; protected set; }

    public virtual void CollectStar(int index)
    {
        m_stars[index] = true;
        OnStarsSet?.Invoke(m_stars);
    }
    
    public virtual void Consolidate()
    {
        if (m_level != null)
        {
            if (m_level.time == 0 || time < m_level.time)
            {
                m_level.time = time;
            }

            if (coins > m_level.coins)
            {
                m_level.coins = coins;
            }
            m_level.stars = stars.Clone() as bool[];
            m_game.RequestSaving();
        }
    }

    protected virtual void Start()
    {
        m_game = Game.instance;
        //我们需要知道当前在哪一关里面(该场景特指的是关卡场景)
        m_level = m_game?.GetCurrentLevel();

        //如果确实时在关卡场景里了
        if (m_level != null)
        {
            m_stars = (bool[])m_level.stars.Clone(); //拿到星星数据
        }

        //通知装载完毕了
        OnScoreLoaded?.Invoke();
    }

    protected void Update()
    {
        //每帧更新时间
        if (!stopTime)
        {
            time += Time.deltaTime;
        }
    }
}
