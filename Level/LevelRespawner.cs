using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class LevelRespawner : Singleton<LevelRespawner>
{
    //fadeOut 淡出    fadeIn 淡入
    public float respawnFadeOutDelay = 1f;
    public float respawnFadeInDelay = 0.5f;
    public float gameOverFadeOutDelay = 1f;
    
    //相机列表
    protected List<PlayerCamera> m_cameras;

    protected Level m_level => Level.instance;
    protected LevelPauser m_pause => LevelPauser.instance;
    protected LevelScore m_score => LevelScore.instance;
    protected Game m_game => Game.instance;

    //Fader就是控制那个_Game_预制体中那个Fader游戏对象的黑色屏幕的显隐的脚本，死了或者复活的时候要黑屏
    protected Fader m_fader => Fader.instance;
    
    [Space(25)]
    public UnityEvent OnGameOver;
    public UnityEvent OnRespawn;

    //玩家死亡后得重置相机
    protected virtual void ResetCameras()
    {
        foreach (var camera in m_cameras)
        {
            camera.Reset();
        }
    }
    
    protected virtual IEnumerator GameOverRoutine()
    {
        //GameOver了就要结算了，先停止计时器
        m_score.stopTime = false;
        
        //等待GameOver的黑屏时间
        yield return new WaitForSeconds(gameOverFadeOutDelay);
        
        //GameOver后就要重新开始这个关卡
        GameLoader.instance.Reload();
        OnGameOver?.Invoke();
    }

    protected virtual IEnumerator RespawnRoutine(bool consumeRetries)
    {
        //复活时就扣一条命
        if (consumeRetries)
        {
            m_game.retries--;
        }

        m_level.player.Respawn();  //让Player复活
        m_score.coins = 0;  //复活了金币也没有了
        
        //重置相机
        ResetCameras();
        OnRespawn?.Invoke();
        
        yield return new WaitForSeconds(respawnFadeInDelay);
        m_fader.FadeIn(() =>
        {
            //玩家复活了，那就要恢复玩家操作
            m_pause.canPause = true;
            m_level.player.inputs.enabled = true;
        });
    }

    protected virtual IEnumerator Routine(bool consumeRetires)
    {
        //复活的时候要停止玩家的操作，游戏此时也不能暂停
        m_pause.Pause(false);
        m_pause.canPause = false;
        m_level.player.inputs.enabled = false;
        
        //还有命就复活，没有就GameOver
        //死掉的时候需要损耗命数 且 命数等于0时 就GameOver
        if (consumeRetires && m_game.retries == 0)
        {
            StartCoroutine(GameOverRoutine());
            yield break;  //直接终止这个Routine协程，不再执行这个协程函数的后面的代码.类似与普通函数里的return
        }

        //等待FadeOut的时间
        yield return new WaitForSeconds(respawnFadeOutDelay);
        //然后复活玩家
        m_fader.FadeOut(() => StartCoroutine(RespawnRoutine(consumeRetires)));
    }

    //死亡事件发送后执行的监听函数
    public virtual void Respawn(bool consumeRetires)
    {
        //玩家死亡后，要想复活，先停掉所有协程，重新来过
        StopAllCoroutines();
        StartCoroutine(Routine(consumeRetires));
    }

    protected virtual IEnumerator RestartRoutine()
    {
        m_pause.Pause(false);
        m_pause.canPause = false;
        m_level.player.inputs.enabled = false;
        yield return new WaitForSeconds(respawnFadeInDelay);
        GameLoader.instance.Reload();
    }

    public virtual void Restart()
    {
        StopAllCoroutines();
        StartCoroutine(RestartRoutine());
    }
    
    protected void Start()
    {
        m_cameras = new List<PlayerCamera>(FindObjectsOfType<PlayerCamera>());
        m_level.player.playerEvents.onDie.AddListener(() => Respawn(true));
    }
}
