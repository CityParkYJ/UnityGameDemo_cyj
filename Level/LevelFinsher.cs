using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LevelFinsher : Singleton<LevelFinsher>
{
    protected Level m_level => Level.instance;
    protected LevelPauser m_pauser => LevelPauser.instance;
    protected GameLoader m_loader => GameLoader.instance;
    protected Game m_game => Game.instance;
    protected LevelScore m_score => LevelScore.instance;

    public float loadingDelay = 1f;

    //是否解锁下一关
    public bool unlockNextLevel;
    
    public string nextLevelScene;
    
    //要退出到那个场景里
    public string exitToScene;
    
    //退出时发送的事件
    public UnityEvent OnExit;
    //结束是发送的事件
    public UnityEvent OnFinish;
    
    protected virtual IEnumerator ExitRoutine()
    {
        //让暂停界面消失，先恢复游戏运行。 因为要先让暂停界面消失再加载场景
        m_pauser.Pause(false);
        m_pauser.canPause = false;  //游戏到此就不能再被暂停了
        
        //停止检测玩家输入
        m_level.player.inputs.enabled = false;
        
        yield return new WaitForSeconds(loadingDelay);

        Game.LockCursor(false);
        m_loader.Load(exitToScene);
        OnExit?.Invoke();
    }
    
    public virtual void Exit()
    {
        //退出前，先把所有的协程停了，退出那么场景里的一切东西都没用了
        StopAllCoroutines();
        
        //启动退出的协程
        StartCoroutine(ExitRoutine());
    }

    protected virtual IEnumerator FinishRoutine()
    {
        m_pauser.Pause(false);
        m_pauser.canPause = false;
        m_score.stopTime = true;
        m_level.player.inputs.enabled = false;
        
        yield return new WaitForSeconds(loadingDelay);

        if (unlockNextLevel)
        {
            m_game.UnlockNextLevel();
        }
        
        Game.LockCursor(false);
        m_score.Consolidate();
        m_loader.Load(nextLevelScene);
        OnFinish?.Invoke();
    }

    public virtual void Finish()
    {
        StopAllCoroutines();
        StartCoroutine(FinishRoutine());
    }
}
