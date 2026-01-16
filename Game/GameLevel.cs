using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameLevel
{
    // 本关是不是被锁住了
    public bool locked;
    // 这一关对应哪个场景
    public string scene;
    // 这一关的名字是什么
    public string name;
    // 这一关的描述是什么
    public string description;
    // 这一关的背景图片
    public Sprite image;
    // 我们固定每一关的星星只有4个
    public static readonly int StarsPerLevel = 3;
    
    public int coins {get; set;}
    public float time {get; set;}
    public bool[] stars { get; set; } = new bool[StarsPerLevel];

    // 读取关卡数据并且赋值
    public virtual void LoadState(LevelData data)
    {
        locked = data.locked;
        coins = data.coins;
        time = data.time;
        stars = data.stars;
    }
    
    // 这是格式化显示最佳时间用的函数，一会会用到的
    public static string FormattedTime(float time)
    {
        // float minutes = Mathf.FloorToInt(time / 60);
        // float seconds = Mathf.FloorToInt(time % 60);
        // float milliseconds = Mathf.FloorToInt((time / 100f) % 100);
        // return minutes.ToString("0") + "'" + seconds.ToString("00") + "''" + milliseconds.ToString("00");
        
        int totalCentiseconds = Mathf.FloorToInt(time * 100); // 总百分之一秒数
        int minutes = totalCentiseconds / (60 * 100);
        int seconds = (totalCentiseconds / 100) % 60;
        int centiseconds = totalCentiseconds % 100;
    
        return $"{minutes}'{seconds:00}'{centiseconds:00}";
    }

    public virtual LevelData ToData()
    {
        return new LevelData()
        {
            locked = this.locked,
            coins = this.coins,
            time = this.time,
            stars = this.stars,
        };
    }
}
