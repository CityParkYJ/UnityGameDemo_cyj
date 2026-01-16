using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//我们要生成一个存档列表，这个列表将展示在我们的UI界面上
public class UISaveList : MonoBehaviour
{
    // 这就是我们刚刚拖了半天的那个存档卡片，当然，它需要一个单独的脚本来控制数据
    public UISaveCard card;
    // 这是在UI上承载这个存档列表的容器
    public RectTransform container;
    // 这就是存档列表
    protected List<UISaveCard> m_cardList = new List<UISaveCard>();
    
    // 是否聚焦到第一个元素上
    public bool focusFirstElement = true;
    
    protected void Awake()
    {
        // 首先，我们要通过一个 保存游戏 的单例类来实现数据的读取与保存，这里既然要把存档显示在UI上，那就是读取数据，当然我们需要读取出来的就是我们的存档内容。
        // 你可以想象一下，我们刚刚拖的UI卡片，每张卡片代表一个存档，那么也就是说我们需要一个列表来存放这些数据，显然data是个列表
        var data = GameSaver.instance.LoadList();
        
        // 既然拿到了列表，那就遍历它，把里面的存档数据都显示出来
        for (int i = 0; i < data.Length; i++)
        {
            // 首先我们要把拖好的预制体UI实例化显示在界面上，然后记录它们
            m_cardList.Add(Instantiate(card, container));
            // 然后把数据填充进去
            m_cardList[i].Fill(data[i], i);
        }
        
        // 如果需要聚焦在第一个元素上面
        if (focusFirstElement)
        {
            // 假如我们的存档数据里面有东西，说明显示的是继续游戏的那个卡片，那就聚焦到Load Game上面
            if (m_cardList[0].isFilled)
            {
                EventSystem.current.SetSelectedGameObject(m_cardList[0].loadButton.gameObject);
            }
            else  // 这说明没有存档，那就显示的是newGame的按钮，那就聚焦到newGame上面
            {
                EventSystem.current.SetSelectedGameObject(m_cardList[0].newGameButton.gameObject);
            }
        }
    }
}
