using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//主界面相关的控制系统
public class GameController : MonoBehaviour
{
    // 既然要控制流程，那肯定要拿到这个实例
    protected Game m_game
    {
        get { return Game.instance; }
    }
    
    // 我们需要制作一个用来换场景的类，显然它也得是一个单例
    protected GameLoader m_loader
    {
        get { return GameLoader.instance; }
    }
    
    // 在Controller内实现 场景更换 的方法
    public virtual void LoadScene(string sceneName) => m_loader.Load(sceneName);
    
    public virtual void AddRetries(int amount) => m_game.retries += amount;
}
