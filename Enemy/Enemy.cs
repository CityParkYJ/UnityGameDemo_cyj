using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity<Enemy>
{
    //敌人看见的物体
    protected Collider[] m_sightOverlaps = new Collider[1024];
    //敌人能攻击到的物体
    protected Collider[] m_currentAttackOverlaps = new Collider[1024];
    
    public Player player { get; protected set; }  //有没有锁定player
    public Health health { get; protected set; }  //血量
    public EnemyStatsManager stats { get; protected set; }  //属性
    public WaypointManager waypoints { get; protected set; }  //路线规划

    public EnemyEvents enemyEvents;   //事件
    
    protected virtual void InitializeTag() => tag = GameTags.Enemy;
    protected virtual void InitializeHealth() => health = GetComponent<Health>();
    protected virtual void InitializeStatsManager() => stats = GetComponent<EnemyStatsManager>();
    protected virtual void InitializeWaypointManager() => waypoints = GetComponent<WaypointManager>();

    public virtual void Accelerate(Vector3 direction, float acceleration, float topSpeed) =>
        Accelerate(direction, stats.currentStat.turningDrag, acceleration, topSpeed);
    
    public virtual void Decelerate() => Decelerate(stats.currentStat.deceleration);
    public virtual void Friction() => Decelerate(stats.currentStat.friction);
    public virtual void Gravity() => Gravity(stats.currentStat.gravity);
    public virtual void SnapToGround() => SnapToGround(stats.currentStat.snapForce);

    public virtual void FaceDirectionSmooth(Vector3 direction) =>
        FaceDirectionSmooth(direction, stats.currentStat.rotationSpeed);

    public override void ApplyDamage(int damage, Vector3 origin)
    {
        //如果 还有血量 且 不在这个受伤之后的无敌时间内
        if (!health.isEmpty && !health.recovering)
        {
            health.Damage(damage);  //执行扣血
            enemyEvents.onDamage?.Invoke();

            if (health.isEmpty)
            {
                controller.enabled = false;
                enemyEvents.onDie?.Invoke();
            }
        }
    }

    //在Update时，敌人要不断去搜索player是否进入锁定范围
    protected virtual void HandleSight()
    {
        if (!player)  //没有锁定到player时
        {
            //用球形射线判断，以自己为中心 半径为spotRange的范围内的所有碰撞体
            int overlaps = Physics.OverlapSphereNonAlloc(position, stats.currentStat.spotRange, m_sightOverlaps);

            for (int i = 0; i < overlaps; i++)
            {
                if (m_sightOverlaps[i].CompareTag(GameTags.Player))
                {
                    if (m_sightOverlaps[i].TryGetComponent(out Player player))
                    {
                        this.player = player;  //索敌
                        enemyEvents.onPlayerSpotted?.Invoke();
                        return;
                    }
                }
            }
        }
        else  //已经锁定player了
        {
            float distance = Vector3.Distance(position, player.transform.position);
            if (player.health.currentHealth == 0 || distance > stats.currentStat.viewRange)
            {
                this.player = null;
                enemyEvents.onPlayerScaped?.Invoke();
            }
        }
    }

    //接触攻击
    protected virtual void ContactAttack()
    {
        if (stats.currentStat.canAttackOnContact)  //能接触攻击时
        {
            //计算能接触到怪物的所有碰撞体
            int overlaps = OverlapEntity(m_currentAttackOverlaps, stats.currentStat.contactOffset);

            for (int i = 0; i < overlaps; i++)
            {
                if (m_currentAttackOverlaps[i].CompareTag(GameTags.Player) &&
                    m_currentAttackOverlaps[i].TryGetComponent(out Player player))
                {
                    //计算 偏移量
                    Vector3 stepping = controller.bounds.max +
                                       Vector3.down * stats.currentStat.contactSteppingTolerance;

                    //player在怪物头顶时能给怪物造成伤害，所以要判断player是不是在怪物上方
                    if (!player.IsPointUnderStep(stepping))  //如果不在怪物上方
                    {
                        //如果怪物能被推开,施加推力给怪物
                        if (stats.currentStat.canContactPushBack)
                        {
                            lateralVelocity = -transform.forward * stats.currentStat.contactPushBackForce;
                        }

                        player.ApplyDamage(stats.currentStat.contactDamage, transform.position);
                        enemyEvents.onPlayerContact?.Invoke();
                    }
                }
            }
        }
    }
    
    protected override void Awake()
    {
        base.Awake();
        InitializeTag();
        InitializeHealth();
        InitializeStatsManager();
        InitializeWaypointManager();
    }

    protected override void OnUpdate()
    {
        HandleSight();
        ContactAttack();
    }
}
