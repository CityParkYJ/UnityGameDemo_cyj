using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

//实体类，玩家也是实体，怪物也是实体，箱子也是实体，所以要抽象
public abstract class Entity :MonoBehaviour
{
    public CharacterController controller { get; protected set;}
    
    public float height => controller.height;  //角色的controller的高度，就是CharacterController创建出来的那个胶囊体的高度
    public float radius => controller.radius;  //胶囊体两端半球的半径
    public Vector3 center => controller.center;  //胶囊体的中心点坐标，注意这里是相对坐标，一般情况下是(0,0,0)
    public Vector3 position => transform.position + center;  //获取人物坐标再加上胶囊体中心的坐标
    public float positionDelta { get; protected set; }  //位置的移动量
    public Vector3 lastPosition { get; set; }  //上一帧的位置
    protected Collider[] m_contactBuffer = new Collider[10];

    protected CapsuleCollider m_collider;
    public SplineContainer rails { get; protected set; }  //在哪条导轨上
    public bool onRails { get; set; }  //是否在导轨上
    protected Rigidbody m_rigidbody;  //这个刚体是为了在导轨上使用自定义碰撞保留的

    public Vector3 velocity { get; set; }

    public Vector3 lateralVelocity
    {
        get{ return new Vector3(velocity.x,0,velocity.z); }
        set{ velocity = new Vector3(value.x,velocity.y,value.z); }
    }

    //定义了垂直速度，我们只用获取或者修改y的值就行
    public Vector3 verticalVelocity
    {
        get { return new Vector3(0, velocity.y, 0); }
        set { velocity = new Vector3(velocity.x, value.y, velocity.z); }
    }
    
    //默认在地面上
    public bool isGrounded { get; protected set; } = true;  
    //实体的实际高度，因为有些时候实体进行一些动作比如蹲下的时候，高度会变化，这里记录它的原始高度
    public float originHeight { get; protected set; }
    // 计算实体未变化size的坐标。就是把坐标从当前实体中心调整到原来的实体中心
    public Vector3 unsizePosition => position - transform.up * height * 0.5f + transform.up * originHeight * 0.5f;
    
    //人物与地面的偏移量，因为是常量，就要设置一个readonly防止别人改动它
    protected readonly float m_groundOffset = 0.1f;

    //controller.stepOffset：台阶偏移量，以米为单位，高度低于该值的台阶不会阻挡前进
    //setPosition 是 角色当前位置坐标减去 y 坐标中的 height * 0.5f - controller.stepOffset的值
    //可以想象为：这个stepPosition在角色的position，然后它的y坐标减去了自身高度的一半，由于position实际上在角色的中心，所以现在stepPosition在角色脚下。然后它又减去了stepOffset，所以它就是在角色下方stepoffset的距离的位置
    public Vector3 stepPosition => position - transform.up * (height * 0.5f - controller.stepOffset);
    
    // 上一次在地面上是什么时候
    public float lastGroundTime { get; protected set; }
    
    public RaycastHit groundHit;   // 记录一下射线发射到脚下碰撞到的物体
    public float groundAngle { get; protected set; }
    public Vector3 groundNormal { get; protected set; }
    public Vector3 localSlopeDirection { get; protected set; }
    
    public EntityEvents entityEvents;
    
    //假如我们之后做了一些buff，给人物上了给加速buff，那他转身跑路的速度都得加快，在这里留个口子，到时候改这些系数就行了
    public float turningDragMultiplier { get; set; } = 1f;
    public float topSpeedMultiplier { get; set; } = 1f;
    public float accelerationMultiplier { get; set; } = 1f;
    public float decelerationMultiplier { get; set; } = 1f;  //刹车速度的倍乘系数
    public float gravityMultiplier { get; set; } = 1f;
    
    public virtual bool IsPointUnderStep(Vector3 point)
    {
        //台阶偏移点如果在射线碰撞坐标的上方，就是true
        return stepPosition.y > point.y;
    }

    public virtual void FaceDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0)
        {
            //计算出转向四元数
            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
            //应用到物体上
            transform.rotation = rotation;
        }
    }

    public virtual void SnapToGround(float force)
    {
        if (isGrounded && verticalVelocity.y <= 0)
        {
            verticalVelocity = Vector3.down * force;
        }        
    }
    
    public virtual void ApplyDamage(int damage, Vector3 origin)
    {
        
    }
    
    //调用处：CapsuleCast(transform.forward,stats.currentStat.pickDistance,out var hit)
    public virtual bool CapsuleCast(Vector3 direction, float distance, int layer = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
    {
        return CapsuleCast(direction, distance, out _,layer, queryTriggerInteraction);
    }

    public virtual bool CapsuleCast(Vector3 direction, float distance, out RaycastHit hit,
        int layer = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
    {
        Vector3 origin = position - direction * radius;  //origin是position 沿 direction 方向移动 radius距离的点
        Vector3 offset = transform.up * (height * 0.5f - radius);
        Vector3 top = origin + offset;
        Vector3 bottom = origin - offset;

        return Physics.CapsuleCast(top, bottom, radius, direction, out hit, distance + radius, layer,
            queryTriggerInteraction);
    }
}

//搞泛型就是为了方便到时候进行操作
public abstract class Entity<T> : Entity where T : Entity<T>
{
    public EntityStatesManager<T> states { get; protected set; }

    protected virtual void InitializedStateManager()
    {
        states = GetComponent<EntityStatesManager<T>>();
    }

    // 初始化角色控制器
    protected virtual void InitializeController()
    {
        controller = GetComponent<CharacterController>();
        if (!controller)
            controller = gameObject.AddComponent<CharacterController>();

        //对它的基础属性进行一些设置
        controller.skinWidth = 0.005f;
        controller.minMoveDistance = 0;
        originHeight = controller.height;
    }

    protected virtual void InitializeCollider()
    {
        m_collider = gameObject.AddComponent<CapsuleCollider>();
        m_collider.height = controller.height;
        m_collider.radius = controller.radius;
        m_collider.center = controller.center;
        m_collider.isTrigger = true;
        m_collider.enabled = false;
    }

    protected virtual void InitializeRigidbody()
    {
        //初始化刚体，当在导轨上时，要加上这个
        m_rigidbody = gameObject.AddComponent<Rigidbody>();
        m_rigidbody.isKinematic = true;
    }
    
    protected virtual void HandleState()
    {
        states.Step();
    }

    protected virtual void HandleController()
    {
        if (controller.enabled)
        {
            controller.Move(velocity * Time.deltaTime);
            return;
        }
        // 没有角色控制器的时候我们还是要用这个
        transform.position += velocity * Time.deltaTime;
    }

    protected virtual void HandleGround()
    {
        //首先要计算角色离地面的高度,这个高度就是角色的controller的高度 * 0.5 再加上人物和地面的偏移量,这个偏移量是个常量
        float distance = (height * 0.5f) + m_groundOffset;

        // 我们需要检测现在角色脚下的情况，这里的判断是如果脚下有东西 且 垂直速度小于等于0，即有可能没有垂直速度，有可能正在下落
        if (SphereCast(Vector3.down, distance, out RaycastHit hit) && verticalVelocity.y <= 0)
        {
            // 如果角色不在地面上
            if (!isGrounded)
            {
                //不在地面上就该下落，这里要检测是否落地
                if (EvaluateLanding(hit))
                {
                    //落地了就进入落地函数
                    EnterGround(hit);
                }
                else
                {
                    HandleHighLedge(hit);
                }
            }else if (IsPointUnderStep(hit.point))  //否则，isGrounded为true时，就要检测这个射线检测到的东西，是否在这个台阶偏移量范围内，是的话就要更新地面了
            {
                UpdateGround(hit);

                if (Vector3.Angle(groundNormal, Vector3.up) >= controller.slopeLimit)
                {
                    //HandleSlopeLimit(hit);
                }
            }
            else
            {
                HandleHighLedge(hit);
            }
        }
        else
        {
            // 如果脚下没东西 或者 垂直速度大于0（人物在上升），执行离开地面的函数
            ExitGround();
        }
    }

    protected virtual void UpdateGround(RaycastHit hit)
    {
        if (isGrounded)
        {
            groundHit = hit;
            groundNormal = groundHit.normal;
            groundAngle = Vector3.Angle(Vector3.up, groundNormal);
            localSlopeDirection = new Vector3(groundNormal.x,0, groundNormal.z).normalized;
            transform.parent = hit.collider.CompareTag(GameTags.Platform) ? hit.transform : null;
        }
    }

    // 接触了要做什么
    protected virtual void HandleContacts()
    {
        // 这里获取到和当前实体接触的所有的碰撞体的数组
        int overlaps = OverlapEntity(m_contactBuffer);

        for (int i = 0; i < overlaps; i++)
        {
            // 如果 碰到的实体不是Trigger 且 碰撞的实体和自身的位置不同
            if (!m_contactBuffer[i].isTrigger && m_contactBuffer[i].transform != transform)
            {
                // 那他们就接触了
                OnContact(m_contactBuffer[i]);
                // 接触完了我们就需要拿到它的监听，这是一个接口，有同样行为的都会被获取到这里，
                // 我们知道我们现在只做了一个ItemBox继承了这个接口，如果以后添加了新的东西，那么在同时接触它们的时候，就要把它们的接触后发生的功能全部开启
                IEntityContact[] listeners = m_contactBuffer[i].GetComponents<IEntityContact>();

                foreach (IEntityContact listener in listeners)
                {
                    listener.OnEntityContact(this);
                }
                
                // 最后这里我们要改一下碰到东西后实体的速度，还记得课程中顶箱子浮在半空的bug吗，就在这里解决
                // 判断 被碰撞的底部是否 大于 去碰撞实体的头部
                if (m_contactBuffer[i].bounds.min.y > controller.bounds.max.y)
                {
                    // 就是说如果在下面去顶，就要把速度设置为0，不能让它在往上飞了。
                    // 这里取小值的时候，你可以想象一下如果我在头顶放了个弹簧，那是不是要加速下落呢？
                    verticalVelocity = Vector3.Min(verticalVelocity, Vector3.zero);
                }
            }
        }
    }

    //检测每帧的移动量
    protected virtual void HandlePosition()
    {
        positionDelta = (position - lastPosition).magnitude;
        lastPosition = position;
    }

    protected virtual void HandleSpline()
    {
        float distance = (height * 0.5f) + height * 0.5f;
        //检测一下，向下的distance距离里面有没有导轨
        if (SphereCast(-transform.up, distance, out RaycastHit hit) &&
            hit.collider.CompareTag(GameTags.InteractiveRail))
        {
            //如果没在导轨上且在下落
            if (!onRails && verticalVelocity.y <= 0)
            {
                //进入导轨
                EnterRail(hit.collider.GetComponent<SplineContainer>());
            }
        }
        else
        {
            ExitRail();
        }
    }

    protected virtual void EnterRail(SplineContainer rails)
    {
        if (!onRails)
        {
            onRails = true;
            this.rails = rails;  //获取到轨道
            entityEvents.onRailEnter?.Invoke();
        }
    }

    public virtual void ExitRail()
    {
        if (onRails)
        {
            onRails = false;
            entityEvents.onRailExit?.Invoke();
        }
    }
    
    // 这个函数目的是为了获取到与角色的胶囊体 碰撞到 的所有collider
    protected virtual int OverlapEntity(Collider[] result, float skinOffset = 0)
    {
        float contactOffset = skinOffset + controller.skinWidth + Physics.defaultContactOffset;
        float overlapsRadius = radius + contactOffset;
        float offset = (height + contactOffset) * 0.5f - overlapsRadius;
        Vector3 top = position + Vector3.up * offset;
        Vector3 bottom = position + Vector3.down * offset;
        // 以上都是在计算检测胶囊体的大小的参数
        return Physics.OverlapCapsuleNonAlloc(bottom, top, overlapsRadius, result);
    }

    protected virtual void OnContact(Collider other)
    {
        if (other != null)
        {
            // 接触时根据各个状态要做出不同的反应，这里需要在EntityStateManager中实现
            states.OnContact(other);
        }
    }
    
    public virtual void Accelerate(Vector3 direction, float turningDrag, float acceleration, float topSpeed)
    {
        //由于算这些数据很费劲啊，如果输入的移动方向无效的话就不要算了
        //要注意，我们传进来的这个direction是个单位向量，而且它的y值是0，也就是说它实际上是我们要达到的目标朝向
        //我们只是目标是这个方向，然后给人物这个方向的加速度，让人物自己去转动，一旦我们的输入停止，加速度就不加了，这样它就可以平滑的转向移动了
        if (direction.sqrMagnitude > 0)
        {
            //两个向量的y值都是0，得到的speed实际上是xz面上这两个向量夹角的余弦值
            //这个lateralVelocity是侧向速度，它的方向代表惯性的方向，它的模长代表在这个方向上的速度
            float speed = Vector3.Dot(direction,lateralVelocity);
            //这个新变量很容易看出来就是：传入的方向向量 * 算出的余弦值 实际上就是往这个方向加了长度
            //direction是单位向量，乘以speed，也就是说newVelocity就是在输入方向上的速度，它的模长代表它在这个方向上的速度值
            //假设我们要转个小弯，那这个newVelocity实际上就是我们在新的方向上获得的速度向量
            Vector3 newVelocity = direction * speed;
            //因为你毕竟要转向到新的方向上去，你得有个转的方向
            Vector3 turningVelocity = lateralVelocity - newVelocity;
            //转向的阻力衰减，这和后面的Vector3.MoveTowards有关系，目的是平滑衰减
            float turningDelta = turningDrag * turningDragMultiplier * Time.deltaTime;
            //目标最高速度
            float targetTopSpeed = topSpeed * topSpeedMultiplier;
            
            //lateralVelocity向量的模长，越长代表侧向速度越快
            //让它和最高速度进行比较，如果没有到最高速度或者它在倒退时（speed < 0 说明新的方向在原来方向的反方向）
            if (speed < 0 || lateralVelocity.magnitude < targetTopSpeed)
            {
                //让speed进行变化，每次变化的数值就是我们计算好的加速度乘以倍乘系数再乘以每一帧的时间间隔
                //说简单点就是 速度 = 加速度 * 时间 这里的时间是每一帧的时间
                speed += acceleration * accelerationMultiplier * Time.deltaTime;
                // 这里目的是将speed钳制在这个给定的范围内，不能超出最高速度，有正负号的原因是速度是有方向的
                speed = Mathf.Clamp(speed, -targetTopSpeed, targetTopSpeed);
            }
            
            //由于speed发生了变化，我们需要更改新的方向上的速度
            newVelocity = speed * direction;
            // 平滑处理
            turningVelocity = Vector3.MoveTowards(turningVelocity,Vector3.zero, turningDelta);
            //计算完成后，我们已经进行了一帧的转向相关的动作，那么此时就要修改一下我们的侧向速度
            lateralVelocity = newVelocity + turningVelocity;
        }
    }

    protected virtual void FaceDirectionSmooth(Vector3 direction, float degreesPerSpeed)
    {
        // 如果侧向速度不为0
        if (direction != Vector3.zero)
        {
            // 获取当前的朝向，注意这里是四元数
            Quaternion rotation = gameObject.transform.rotation;
            //目标方向就是我们侧向速度的方向，因为平滑转动要随着侧向速度的改变而改变，所以让他绕y轴正方向进行旋转
            Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
            // 我们要让他平滑的转动，那就要算出每帧的转动角度，这里用转动速度 * 每帧时间
            float rotateDelta = degreesPerSpeed * Time.deltaTime;
            //真正的让他转起来，让当前朝向朝着目标朝向每帧转动rotationDelta的角度进行旋转
            gameObject.transform.rotation = Quaternion.RotateTowards(rotation, target, rotateDelta);   
        }
    }

    public virtual void Decelerate(float deceleration)
    {
        //每帧要减掉的速度
        float decelerateDelta = deceleration * decelerationMultiplier * Time.deltaTime;
        //让侧向速度的模长减少decelerateDelta
        lateralVelocity = Vector3.MoveTowards(lateralVelocity, Vector3.zero, decelerateDelta);
    }
    
    public virtual void Gravity(float gravity)
    {
        if (!isGrounded)
        {
            verticalVelocity += Vector3.down * gravity * gravityMultiplier * Time.deltaTime;
        }
    }

    // 这里是我们做射线检测的函数，传入的参数是：
    // 检测的方向，检测的距离，返回碰到的物体，检测所在的物理层级（默认是Default），检测该射线是否命中触发器（默认忽略)
    public virtual bool SphereCast(Vector3 direction, float distance, out RaycastHit hit,
        int layer = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
    {
        //算出我们要发射的射线长度，这里为啥要减去半径呢，是因为球形射线检测的时候发射的是一个带一个半球的圆柱体，实际上检测的就是人物脚下offset距离碰到地面没有
        float castDistance = Mathf.Abs(distance - radius);

        return Physics.SphereCast(position,radius,direction,out hit,castDistance,layer,queryTriggerInteraction);
        // 到此我们就得到了脚下有没有东西的结果了
    }

    /*
    public virtual bool IsPointUnderStep(Vector3 point)
    {
        //台阶偏移点如果在射线碰撞坐标的上方，就是true
        return stepPosition.y > point.y;
    }
    */

    // 检测是否落地
    protected virtual bool EvaluateLanding(RaycastHit hit)
    {
        // hit.point 是 世界空间中射线命中碰撞体的撞击点
        // 判断:射线碰撞点是否在台阶偏移点下方 && 射线碰撞点的法线向量于y轴正方向的夹角是否小于角色控制器的坡度限制
        return IsPointUnderStep(hit.point) && Vector3.Angle(hit.normal, Vector3.up) < controller.slopeLimit;
    }
    
    protected virtual void HandleHighLedge(RaycastHit hit)
    {
        // 空着先不写
    }

    protected virtual void EnterGround(RaycastHit hit)
    {
        //不在地面上才能落地
        if (!isGrounded)
        {
            // 记录碰撞到的东西
            groundHit = hit;
            // 更改落地状态
            isGrounded = true;
            // 发送落地事件
            entityEvents.onGroundEnter?.Invoke();
        }
    }

    protected virtual void ExitGround()
    {
        // 如果在地面上，我们要让它离开地面
        if (isGrounded)
        {
            // 所以设成false
            isGrounded = false;
            // 角色飞到了空中，那它肯定不会有父对象，直接设置为空
            transform.parent = null;
            // 记录一下上次在地面上的时间是什么时候，这个没有声明，我们在上面声明
            lastGroundTime = Time.time;
            // 垂直速度应该大于0，小于0就取0
            // 这里又是为啥呢？因为你要离开地面了，垂直速度还是向下的，你怎么离开，只能向上或者为0时才有可能离开地面，向下时要么是在下落要么落地了。
            verticalVelocity = Vector3.Max(verticalVelocity, Vector3.zero);
            // 调用实体事件，实体离开地面的时候发送事件
            entityEvents.onGroundExit?.Invoke();
        }
    }
    
    //看看点是否合适
    public virtual bool FitInPosition(Vector3 position)
    {
        float radius = controller.radius - controller.skinWidth;  //角色控制器半径 - 角色控制器的碰撞皮肤宽度
        float offset = height * 0.5f - radius;  //偏移量 是半身高 - 半径（即胶囊体圆柱部分高度的一半）
        Vector3 top = position + Vector3.up * offset;  //“检测胶囊体” 的圆柱上部中心点 是 当前角色位置加上向上偏移量
        Vector3 bottom = position + Vector3.down * offset;  //"检测胶囊体" 的圆柱下部中心点 是 当前位置加上向下偏移量
        
        //检查有没有物体和这个设定的胶囊体重合，没有重合的时候才能爬上去，不然爬上去就被挡住了
        return !Physics.CheckCapsule(top,bottom,radius,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
    }

    public virtual void UseCustomCollision(bool value)
    {
        controller.enabled = !value;  //首先停掉角色控制器，这里面的碰撞我们就不用了，相反关闭自定义碰撞时要开启

        if (value)
        {
            //重新初始化碰撞体和刚体
            InitializeCollider();
            InitializeRigidbody();
        }
        else  //否则就是销毁自定义的碰撞体和刚体
        {
            Destroy(m_collider);
            Destroy(m_rigidbody);
        }
    }

    protected virtual void OnUpdate()
    {
        
    }
    
    protected virtual void Awake()
    {
        InitializedStateManager();
        InitializeController();
    }

    protected virtual void Update()
    {
        if (controller.enabled || m_collider != null)
        {
            HandleState();
            HandleController();
            // 检测是否在地面上
            HandleGround();
            // 我们添加了一个新的控制，在碰撞时要做的事情
            HandleContacts();
            HandleSpline();  //判断导轨状态
            OnUpdate();
        }
    }

    protected virtual void LateUpdate()
    {
        if (controller.enabled)
        {
            HandlePosition();
        }
    }
}
