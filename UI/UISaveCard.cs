using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//实现对UI界面上的卡片数据的控制
public class UISaveCard : MonoBehaviour
{
    // 不管你点了新游戏还是加载游戏，都要切换到下一个场景了，所以这里要知道下一个场景是谁
    public string nextScene;
    
    [Header("Text Formatting")] // 这是显示在卡片上的信息的"格式"
    public string retiresFormat = "00";
    public string starsFormat = "00";
    public string coinsFormat = "000";
    public string dateFormat = "MM/DD/YY HH:MM";
    
    [Header("UI Elements")]  //这里就是对应的UI控件,挂载这个脚本到卡片预制体上面之后，要把对应的控件拖上
    public Text retires;
    public Text stars;
    public Text coins;
    public Text createAt;
    public Text updateAt;
    public Button loadButton;
    public Button deleteButton;
    public Button newGameButton;
    
    [Header("Containers")] // 这里是记录显示 有数据的卡片 还是 没数据的新游戏卡片
    public GameObject dataContainers;
    public GameObject emptyContainers;

    // GameData就是游戏的存档类，它规定了存档里面有什么数据
    protected GameData m_data;
    // 这张卡片在数组里的位置
    protected int m_index;
    // 当前卡片有没有存档数据
    public bool isFilled { get; protected set; }

    // 这里代表按钮的指令
    public virtual void Load()
    {
        Game.instance.LoadState(m_index, m_data);
        GameLoader.instance.Load(nextScene);
    }
    
    public virtual void Delete()
    {
        
    }
    
    // 如果没存档，那就要创建存档
    public virtual void Create()
    {
        // 在GameData里面创建存档
        GameData data = GameData.Create();
        GameSaver.instance.Save(data, m_index);
        Fill(data, m_index);
        EventSystem.current.SetSelectedGameObject(loadButton.gameObject);
    }
    
    //若UISaveCard卡片中没有存档数据，该方法则是将数据填充进去
    public virtual void Fill(GameData data, int index)
    {
        m_index = index;
        isFilled = data != null ? true : false;
        dataContainers.SetActive(isFilled);
        emptyContainers.SetActive(!isFilled);
        loadButton.interactable = isFilled;
        deleteButton.interactable = isFilled;
        newGameButton.interactable = !isFilled;
        if (data != null)
        {
            m_data = data;
            retires.text = data.retries.ToString(retiresFormat);
            stars.text = data.retries.ToString(starsFormat);
            coins.text = data.retries.ToString(coinsFormat);
            createAt.text = DateTime.Parse(data.createdAt).ToString(dateFormat);
            updateAt.text = DateTime.Parse(data.updateAt).ToString(dateFormat);
        }
    }
    
    protected void Start()
    {
        // 给这些按钮加监听
        loadButton.onClick.AddListener(Load);
        deleteButton.onClick.AddListener(Delete);
        newGameButton.onClick.AddListener(Create);
    }
}
