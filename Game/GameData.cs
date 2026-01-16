using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]  // 注意我们要使用unity提供的序列化类，这里要保存的类必须是可序列化的
public class GameData  //游戏的存档类，它规定了存档里面有什么数据
{
    public int retries;
    public string createdAt;
    public string updateAt;
    public LevelData[] levels;  //这代表每一关的数据，它又是什么呢？

    // 创建存档数据
    public static GameData Create()
    {
        // new 一个新的存档出来
        return new GameData()
        {
            retries = Game.instance.initialRetries,
            createdAt = DateTime.UtcNow.ToString(),
            updateAt = DateTime.UtcNow.ToString(),
            levels = Game.instance.levels.Select((level) =>
            {
                return new LevelData()
                {
                    locked = level.locked
                };
            }).ToArray()
        };
    }
}
