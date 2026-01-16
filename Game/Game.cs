using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

// 这是继承了MonoBehaviour的单例类，我们可能会有很多这样的管理类，管理游戏流程的，管理怪物刷新的等等
// 单例类的套路就是要有一个私有的静态的实例属性，有一个共有的静态的获取实例的方法，而它本身的构造函数是不能被调用的
// 虽然我们这里没写私有的无参构造，但要是你调用了单例类的构造函数，那就说明你根本不了解单例模式
public class Game : Singleton<Game>
{
    public int initialRetries = 3;
    
    // 从存档中读取出的一些数据
    protected int m_retries;
    protected DateTime m_createAt;
    protected DateTime m_updateAt;
    protected int m_dataIndex;
    
    public List<GameLevel> levels;
    public UnityEvent<int> OnRetriesSet;
    public UnityEvent OnSavingRequested;
    
    public int retries
    {
        get{ return m_retries; }
        set
        {
            m_retries = value;
            OnRetriesSet?.Invoke(m_retries);
        }
    }
    
    // 既然要控制整个游戏的流程，那这个实例就不能被销毁，游戏关闭之前它必须一直存在
    protected override void Awake()
    {
        base.Awake();
        retries = initialRetries;
        DontDestroyOnLoad(gameObject);
    }

    public static void LockCursor(bool value = true)
    {
        // 平台的判断，在pc上才有鼠标
        #if UNITY_STANDALONE
            Cursor.visible = !value;
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
        #endif
    }

    public virtual void LoadState(int index, GameData data)
    {
        retries = data.retries;
        m_createAt = DateTime.Parse(data.createdAt);
        m_updateAt = DateTime.Parse(data.updateAt);
        m_dataIndex = index;

        for (int i = 0; i < data.levels.Length; i++)
        {
            // 读取存档中打过的关卡(或能理解成将存档中打过的关卡的数据读取到List<GameLevel>中)
            levels[i].LoadState(data.levels[i]);
        }
    }

    public virtual GameLevel GetCurrentLevel()
    {
        string scene = GameLoader.instance.currentScene;
        return levels.Find((level) => level.scene == scene);
    }

    public virtual int GetCurrentLevelIndex()
    {
        string currentScene = GameLoader.instance.currentScene;
        return levels.FindIndex((level) => level.scene == currentScene);
    }

    public virtual void UnlockNextLevel()
    {
        int nextLevelIndex = GetCurrentLevelIndex() + 1;
        if (nextLevelIndex > 0 && nextLevelIndex <= levels.Count - 1)
        {
            levels[nextLevelIndex].locked = false;
        }
    }

    public virtual LevelData[] ToLevelData()
    {
        return levels.Select((level) => level.ToData()).ToArray();
    }

    public virtual GameData ToData()
    {
        return new GameData()
        {
            retries = m_retries,
            createdAt = m_createAt.ToString(),
            updateAt = DateTime.UtcNow.ToString(),
            levels = ToLevelData()
        };
    }

    public virtual void RequestSaving()
    {
        GameSaver.instance.Save(ToData(),m_dataIndex);
        OnSavingRequested?.Invoke();
    }
}
