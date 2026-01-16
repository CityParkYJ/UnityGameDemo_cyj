using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Collectable : MonoBehaviour
{
    [Header("General Settings")] 
    public GameObject display;  // 可收集物的模型，不管是金币还是什么道具都是一样的
    public ParticleSystem particle;
    public float ghostingDuration = 0.5f;
    public bool collectOnContact = true;
    public int times = 1;
    
    [Header("Visibility Settings")]
    public bool hidden;
    public float quickShowHeight = 2f;
    public float quickShowDuration = 0.5f;
    public float hideDuration = 0.5f;
    
    [Header("Life Time Settings")] 
    public bool hasLifeTime;
    public float lifeTimeDuration = 5f;
    
    [Header("Physics Settings")]
    public bool usePhysics;
    public float gravity = 15f;
    public Vector3 initialVelocity = new Vector3(0,12,0);
    public bool randomizeInitialDirection = true;
    public float collisionRadius = 0.5f;
    public float bounciness = 0.98f;
    public float maxBounceYVelocity = 10f;
    public float minForceToStopPhysics = 3f;

    [Header("Stop Physics Settings")] 
    public bool canStopPhysics;
    public int stopPhysicsOnGroundTimes = 3;

    [Header("Audio Settings")] 
    public AudioClip clip;
    public AudioClip collisionClip;

    [Space(15)]
    public PlayerEvent onCollect;  // 这里这个PlayerEvent是继承UnityEvent<Player> 的类
    
    protected AudioSource m_audio;
    protected Collider m_collider;
    protected Vector3 m_velocity;
    protected bool m_vanished;
    protected bool m_ghosting = true;
    protected float m_elapsedGhostingTime;
    protected float m_elapsedLifeTime;
    protected int onGroundTimes = 0;

    protected const float k_verticalMinRotation = 0;
    protected const int k_verticalMaxRotation = 30;
    protected const int k_horizontalMinRotation = 0;
    protected const int k_horizontalMaxRotation = 360;
    
    //初始化音效
    protected virtual void InitializeAudio()
    {
        // 试试能不能拿到音效组件，拿不到就给他添加一个
        if (!TryGetComponent(out m_audio))
            m_audio = gameObject.AddComponent<AudioSource>();
    }

    // 初始化可收集物的碰撞体
    protected virtual void InitializeCollider()
    {
        //获取到挂载这个脚本的可收集物的碰撞体
        m_collider = GetComponent<Collider>();
        // 设置它为Trigger，因为你不能和player进行实体碰撞，既然要吃这个东西，和触发器碰撞到就行了
        m_collider.isTrigger = true;
    }
    
    // 初始化位置
    protected virtual void InitializeTransform()
    {
        // 让它在世界坐标下
        transform.parent = null;
        // 对象与世界轴或父轴完全对齐，也就是说归零它的旋转。
        transform.rotation = Quaternion.identity;
    }

    // 初始化展示
    protected virtual void InitializeDisplay()
    {
        // 如果它是藏在箱子里的，hidden = true，那就让它失活
        // 如果它不在箱子里，那就让它显示
        display.SetActive(!hidden);
    }
    
    // 初始化速率
    protected virtual void InitializeVelocity()
    {
        // 金币被从箱子里面顶出来的时候肯定有一个向上的速度，所以初始化了这个initialVelocity是带有初始值的，如果后期设计了向别的方向飞的可收集物，还可以在Unity中修改它
        // 那既然要向上飞，方向自然要向上，获取向上的单位向量
        Vector3 direction = initialVelocity.normalized;
        // 你要向上飞就得有个向上的力，正好就是速率的模长
        float force = initialVelocity.magnitude;
        // 为了让金币飞出来的更加有张力，我们每次顶出来的时候要有一些旋转上的偏移，即你不能让每次金币飞出来的动作都一样吧
        // 所以这里设置一个属性，判断让不让它随机旋转
        if (randomizeInitialDirection)
        {
            // 如果让随机旋转，那就旋转值设个随机数
            float randomY = UnityEngine.Random.Range(k_horizontalMinRotation, k_horizontalMaxRotation);
            float randomZ = UnityEngine.Random.Range(k_verticalMinRotation, k_verticalMaxRotation);
            direction = Quaternion.Euler(0, randomY, randomZ) * direction;
            // direction = Quaternion.Euler(0, 0, randomZ) * direction;
            // direction = Quaternion.Euler(0, randomY, 0) * direction;
            // 要注意的是随机的旋转改变了金币飞出后运动的方向
        }
        // 设置金币的速率，让金币随机的飞向不同的方向
        m_velocity = direction * force;
    }

    protected virtual void HandleGhosting()
    {
        // 如果在ghosting
        if (m_ghosting)
        {
            // 让 流逝ghosting时间 增加
            m_elapsedGhostingTime += Time.deltaTime;
            // 如果 流逝的ghosting时间 大于等于 设定好的ghosting的时间
            if (m_elapsedGhostingTime >= ghostingDuration)
            {
                m_ghosting = false;  // 停止ghosting
                m_elapsedGhostingTime = 0;   // 重置 流逝时间
            }
        }
    }

    protected virtual void HandleLeftTime()
    {
        // 首先这个物体得有生命时间，没有就说明它不会消失
        if (hasLifeTime)
        {
            // 给 流逝的生命时间增加
            m_elapsedLifeTime += Time.deltaTime;
            // 到达临界值
            if (m_elapsedLifeTime >= lifeTimeDuration)
            {
                // 物体消失
                Vanish();
            }
        }
    }

    public virtual void Vanish()
    {
        // 消失了就拿不到了，就没了
        if (!m_vanished)
        {
            m_vanished = true;
            m_elapsedLifeTime = 0;
            display.SetActive(false);
            m_collider.enabled = false;
        }
    }

    protected virtual void HandleMovement()
    {
        // 这里主要是重力影响
        m_velocity.y -= gravity * Time.deltaTime;
    }

    protected virtual void HandleSweep()
    {
        // 首先获取它运动的方向
        Vector3 direction = m_velocity.normalized;
        // 然后获取它运动的速度
        float magnitude = m_velocity.magnitude;
        // 计算它一帧要运动的距离
        float distance = magnitude * Time.deltaTime;
        if (Physics.SphereCast(transform.position, collisionRadius, direction, out RaycastHit hit, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            // 如果检测到的碰撞体不是玩家
            if (!hit.collider.CompareTag(GameTags.Player))
            {
                // 获取碰到这个物体后的反弹方向
                Vector3 bounceDirection = Vector3.Reflect(direction, hit.normal);
                // 重新设定速率，因为速率是有方向的，碰到墙上地上等地方要反弹的话就得改变它，bounciness 是衰减的系数
                m_velocity = bounceDirection * magnitude * bounciness;
                // 反弹得有个度，不能说你速度很快一下弹飞了，所以在二者之间取个最小值
                m_velocity.y = Mathf.Min(m_velocity.y, maxBounceYVelocity);
                // 不是player吃了金币，那就播放金币撞墙的音效
                m_audio.Stop();
                m_audio.PlayOneShot(collisionClip);
                
                //判断一下接触的物体是不是地面
                if (hit.normal == Vector3.up)
                {
                    onGroundTimes++;
                }
                
                // （如果垂直速度到了临界值） 或 （如果允许在几次碰撞后关闭物理，且关闭次数也已经达到了）我们就得让他停下来了，不能弹个没完没了
                if(m_velocity.y <= minForceToStopPhysics || (onGroundTimes >= stopPhysicsOnGroundTimes && canStopPhysics))
                    // 关闭这些物理的计算
                    usePhysics = false;
            }
        }
        // 最后应用一下它的位置改变
        transform.position += m_velocity * Time.deltaTime;
    }

    //收集函数
    public virtual void Collect(Player player)
    {
        // 要收集金币，首先它不能是消失了
        // ghosting 就是在金币从箱子里面爆出来的时候不要立刻能够吃到，直到ghosting结束了才能吃到
        if (!m_vanished && !m_ghosting)
        {
            // 如果是没藏起来的
            if (!hidden)
            {
                // 直接消失
                Vanish();
                // 播放特效（如果有的话）
                if (particle != null)
                {
                    particle.Play();
                }   
            }
            else  // 如果藏起来了
            {
                // 开启携程展示金币最后的动作
                StartCoroutine(QuickShowRoutine());
            }
            // 开启携程 收集金币
            StartCoroutine(CollectRoutine(player));
        }
    }

    protected virtual IEnumerator CollectRoutine(Player player)
    {
        // 假如你一次要收集多个东西的时候，就需要循环收集，目前这里只收集一个，所以 times 是 1
        for (int i = 0; i < times; i++)
        {
            m_audio.Stop();
            m_audio.PlayOneShot(clip);
            onCollect.Invoke(player);
            yield return new WaitForSeconds(0.1f);
        }
    }

    protected virtual IEnumerator QuickShowRoutine()
    {
        // 流逝时间
        float elapsedTime = 0f;
        // 保存金币的位置
        Vector3 initializePosition = transform.position;
        // 设定金币要到什么地方去
        Vector3 targetPosition = initializePosition + Vector3.up * quickShowHeight;
        // 让金币激活
        display.SetActive(true);
        // 关掉金币的碰撞体
        m_collider.enabled = false;
        // 当流逝时间 小于 展示时间 的时候
        while (elapsedTime < quickShowDuration)
        {
            // 算一下展示的进度
            float t = elapsedTime / quickShowDuration;
            // 让金币朝着目标方向插值移动，每次移动的比例由展示进度控制
            transform.position = Vector3.Lerp(initializePosition,targetPosition,t);
            // 让流逝时间增加
            elapsedTime += Time.deltaTime;
            // 每轮执行一下
            yield return null;
        }
        // 调整金币坐标到目标点
        transform.position = targetPosition;
        // 等待 hideDuration 时间
        yield return new WaitForSeconds(hideDuration);
        // 把金币放回箱子里再让它消失
        transform.position = initializePosition;
        Vanish();
        
        // 金币收集完了，这个对象就没有用了，所以把它关掉
        gameObject.SetActive(false);
    }
    
    // 一开始的时候我们要初始化场景里面的这些可收集物
    protected virtual void Awake()
    {
        // 首先初始化音效，吃金币会有对应的音效
        InitializeAudio();
        // 接下来初始化碰撞体
        InitializeCollider();
        // 初始化它的位置
        InitializeTransform();
        // 初始化展示
        InitializeDisplay();
        // 初始化速率
        InitializeVelocity();
    }
    
    // 初始化完了，那就得看看怎么使用
    protected virtual void Update()
    {
        // 有的时候金币你长时间不吃就会消失，所以这里判断一下它消失了没有
        if (!m_vanished)
        {
            // 处理幽灵时间
            HandleGhosting();
            // 处理剩余时间
            HandleLeftTime();
            // 如果启用物理效果，也就是这个可收集物会移动，不是固定在一个地方的
            if (usePhysics)
            {
                // 处理移动（主要是重力）
                HandleMovement();
                // 处理滑动相关
                HandleSweep();
            }
        }
    }

    // 判断当Trigger触发时
    protected virtual void OnTriggerStay(Collider other)
    {
        // 如果收集物在接触的状态了，并且接触这个收集物的collider是player
        if (collectOnContact && other.CompareTag(GameTags.Player))
        {
            if (other.TryGetComponent<Player>(out Player player))
            {
                // 那么就尝试拿到 player，然后进行金币收集
                Collect(player);
            }
        }
    }
    
    // 画个线
    protected void OnDrawGizmos()
    {
        if (usePhysics)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, collisionRadius);
        }
    }
}
