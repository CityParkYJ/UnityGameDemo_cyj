using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

//暂停界面
public class LevelPauser : Singleton<LevelPauser>
{
    public bool canPause { get; set; }
    public bool isPaused { get; protected set; }
    public UIAnimator pauseScreen;
    
    // 暂停时和恢复时发送的事件
    public UnityEvent OnPause;
    public UnityEvent OnResume;
    
    // 暂停操作
    public virtual void Pause(bool value)
    {
        // 如果输入的值和是否暂停的值不同，才需要改变状态
        if (isPaused != value)
        {
            //如果没有暂停，那就是要暂停
            if (!isPaused)
            {
                Game.LockCursor(false);  // 先解锁鼠标，因为在游戏中鼠标是要被锁住的
                isPaused = true;
                Time.timeScale = 0;
                pauseScreen.SetActive(true);  // 激活暂停窗口
                pauseScreen?.Show();
                OnPause?.Invoke();
            }
            else  // 否则就是要取消暂停
            {
                Game.LockCursor();  // 先锁定鼠标
                // 恢复状态
                isPaused = false;
                Time.timeScale = 1;
                pauseScreen?.Hide();
                OnResume?.Invoke();
            }
        }
    }
}
