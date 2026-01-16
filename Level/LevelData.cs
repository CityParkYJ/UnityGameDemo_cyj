using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    // 是否被锁住，你下一关没打完的时候下下一关肯定是锁住的，打过的关卡肯定是解锁的
    public bool locked;
    // 你在这一关拿到了多少金币
    public int coins;
    // 你在这一关用了多少时间
    public float time;
    // 你在这一关拿到了几颗星，这里又引出了GameLevel类
    public bool[] stars = new bool[GameLevel.StarsPerLevel];
}
