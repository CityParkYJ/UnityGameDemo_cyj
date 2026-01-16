using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public string retiresFormat = "00";
    public string heartsFormat = "0";
    public string coinsFormat = "000";
    
    [Header("UI Elements")] 
    public Text retires;
    public Text hearts;
    public Text coins;
    public Text timer;
    public Image[] starsImages;
    
    protected Game m_game;
    protected LevelScore m_score;
    protected Player m_player;

    protected float timerStep;
    protected static float timerRefreshRate = 0.1f;
    
    //给对应的数据显示到HUD上面去
    protected virtual void UpdateCoins(int coinsAmount)
    {
        coins.text = coinsAmount.ToString(coinsFormat);
    }

    protected virtual void UpdateRetires(int retiresAmount)
    {
        retires.text = retiresAmount.ToString(retiresFormat);
    }

    //血量直接拿player里的血量
    protected virtual void UpdateHearts()
    {
        hearts.text = m_player.health.currentHealth.ToString(heartsFormat);
    }
    
    //由于星星传的是bool数组，所以需要遍历，同时事件类型也需要设置为参数为bool[]的
    protected virtual void UpdateStars(bool[] value)
    {
        for (int i = 0; i < starsImages.Length; i++)
        {
            starsImages[i].enabled = value[i];
        }
    }
    
    //把时间显示到界面上，显示的是m_score.time
    protected virtual void UpdateTimer()
    {
        timerStep += Time.deltaTime;  //加上每帧的时间
        //时间精确到0.1，所以时间步长大于0.1了才能加上去，不然一直在更改同样的值就没有意义了
        if (timerStep >= timerRefreshRate)
        {
            timer.text = GameLevel.FormattedTime(m_score.time);
            timerStep = 0;  //每更新完时间说明步长已经大于0.1了，将其归零，重新开始计时
        }
    }

    //加完监听后需要刷新一下HUD上面的显示内容，保证HUD上的初始值正确
    public virtual void Refresh()
    {
        UpdateCoins(m_score.coins);
        UpdateRetires(m_game.retries);
        UpdateHearts();
        UpdateStars(m_score.stars);
    }
    
    //刚开始要初始化一些数据并加监听
    protected void Awake()
    {
        m_game = Game.instance;
        m_score = LevelScore.instance;
        m_player = FindObjectOfType<Player>();
        
        //在LevelScore加载后，就要给这些具体的数据改变的事件添加对应的监听了
        //在LevelScore加载完后才能改变这些数据
        m_score.OnScoreLoaded.AddListener(() =>
        {
            m_score.OnCoinsSet.AddListener(UpdateCoins);
            m_score.OnStarsSet.AddListener(UpdateStars);
            m_player.health.OnHealthChange.AddListener(UpdateHearts);
            m_game.OnRetriesSet.AddListener(UpdateRetires);
            Refresh();
        });
    }

    protected virtual void Update()
    {
        UpdateTimer();
    }
}
