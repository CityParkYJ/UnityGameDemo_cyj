using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

//用来换场景的类
public class GameLoader : Singleton<GameLoader>
{
    // 在开始加载场景时要发送的事件
    public UnityEvent OnLoadStart;
    // 在加载完成时要发送的事件
    public UnityEvent OnLoadFinish;

    public string currentScene => SceneManager.GetActiveScene().name;
    
    // 是否在加载了
    public bool isLoading { get; protected set; }
    // 加载进度
    public float loadingProgress { get; protected set; }
    // 既然要加载场景，中间肯定要播放一些动画
    public UIAnimator loadingScreen;
    
    [Header("Minimum Time")] 
    public float startDelay = 1f;   // 开始加载的等待时间
    public float finishDelay = 1f;  // 结束加载的等待时间
    
    public virtual void Load(string sceneName)
    {
        // 这里使用携程来异步加载场景，减少卡顿
        StartCoroutine(LoadRoutine(sceneName));
    }

    public virtual void Reload()
    {
        StartCoroutine(LoadRoutine(currentScene));
    }

    protected virtual IEnumerator LoadRoutine(string sceneName)
    {
        // 发送开始加载的事件
        OnLoadStart?.Invoke();
        // 设置为正在加载
        isLoading = true;
        // 将加载时的相关动画激活
        loadingScreen.SetActive(true);
        // 播放相关的动画
        loadingScreen.Show();
        
        // 真正加载场景前的事情做完后，即动画也开始播放了之后才能去加载场景，避免卡顿
        // 所以这里等一秒
        yield return new WaitForSeconds(startDelay);
        // 异步加载场景
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        // 在加载没有完成的时候，每轮调整进度，用来做进度条
        while (!operation.isDone)
        {
            // 每5帧更新一次UI
            if(Time.frameCount % 5 == 0)
                loadingProgress = operation.progress;
            
            // 一定要记得加上这个，不然程序就会卡在这里
            yield return null;  //这行代码加在这里有很多学问（可以去看看AI的讲解）
                                //yield return null 是 Unity 协程中控制执行节奏的生命线。它确保异步操作能逐步推进，同时保持程序响应性。删除这行代码会导致灾难性后果——游戏完全冻结，破坏用户体验。理解这一点对编写流畅的加载系统至关重要
        }
        // 最后isDone了，进度肯定是100%了，所以在这里更新
        loadingProgress = 1;
        // 完成加载后等待一秒
        yield return new WaitForSeconds(finishDelay);
        // 完成加载，把加载界面关掉并发送完成加载的事件
        isLoading = false;
        loadingScreen.Hide();
        OnLoadFinish?.Invoke();
    }
}
