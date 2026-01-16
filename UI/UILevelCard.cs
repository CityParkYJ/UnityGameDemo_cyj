using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILevelCard : MonoBehaviour
{
    // 预制体中的文本，我们需要改变它们
    public Button play;
    public Text title;
    public Text description;
    public Text coins;
    public Text time;
    public Image image;
    public Image[] starsImages;
    public string scene { get; set; }
    
    // 是否被锁住
    protected bool m_locked;

    public bool locked
    {
        get{ return m_locked; }
        set
        {
            m_locked = value;
            play.interactable = !m_locked;
        }
    }
    
    // Play按钮点击后要进入实际的游戏场景了
    public virtual void Play()
    {
        GameLoader.instance.Load(scene);
    }

    // 同样的，要把获取到的关卡数据填充到卡片上显示
    public virtual void Fill(GameLevel level)
    {
        if (level != null)
        {
            m_locked = level.locked;
            scene = level.scene;
            title.text = level.name;
            description.text = level.description;
            // 格式化最佳时间显示的方式
            time.text = GameLevel.FormattedTime(level.time);
            coins.text = level.coins.ToString("000");
            image.sprite = level.image;
            for (int i = 0; i < starsImages.Length; i++)
            {
                starsImages[i].enabled = level.stars[i];
            }
        }
    }

    protected void Start()
    {
        play.onClick.AddListener(Play);
    }
}
