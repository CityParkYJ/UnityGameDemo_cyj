using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerFootsteps : MonoBehaviour
{
    protected Player m_player;
    protected AudioSource m_audio;
    protected Vector3 m_lastLateralPosition;
    
    protected Dictionary<string,AudioClip[]> m_landings = new Dictionary<string,AudioClip[]>();
    protected Dictionary<string,AudioClip[]> m_footsteps = new Dictionary<string,AudioClip[]>();
    
    [System.Serializable]
    public class Surface
    {
        public string tag;
        public AudioClip[] footsteps;
        public AudioClip[] landings;
    }

    [Header("General Settings")] 
    public float footstepVolume = 0.3f;
    public float stepOffset = 1.25f;  //只有当player移动的距离超过该值才发出脚步声
    
    [Space(15)]
    public AudioClip[] defaultLandings;
    public AudioClip[] defaultFootsteps;
    public Surface[] surfaces;
    
    
    //播放随机音效
    protected virtual void PlayRandomClip(AudioClip[] clips)
    {
        if (clips.Length > 0)
        {
            int index = UnityEngine.Random.Range(0, clips.Length);
            m_audio.PlayOneShot(clips[index], footstepVolume);
        }
    }
    
    protected virtual void Landing()
    {
        if (!m_player.onWater)  //不在水里时才能有落地的声音
        {
            if (m_landings.ContainsKey(m_player.groundHit.collider.tag))  //检查地面类型是啥
            {
                PlayRandomClip(m_landings[m_player.groundHit.collider.tag]);
            }
            else  //啥也不是就播放默认音效
            {
                PlayRandomClip(defaultLandings);
            }
        }
    }
    
    protected void Start()
    {
        m_player = GetComponent<Player>();
        m_player.entityEvents.onGroundEnter.AddListener(Landing);  //监听，落地时发出落地声

        if (!TryGetComponent(out m_audio))
        {
            m_audio = gameObject.AddComponent<AudioSource>();
        }
        
        //初始化音效数组
        foreach (var surface in surfaces)
        {
            m_landings.Add(surface.tag, surface.landings);
            m_footsteps.Add(surface.tag, surface.landings);
        }
    }

    protected virtual void Update()
    {
        //如果玩家在地面上 且 在走路状态
        if (m_player.isGrounded && m_player.states.IsCurrentOfType(typeof(WalkPlayerState)))
        {
            //走路得走出一步的距离了才能有脚步声，不然移动0.00001也要有声就炸了
            Vector3 position = transform.position;
            Vector3 lateralPosition = new Vector3(position.x, 0, position.z);
            float distance = (m_lastLateralPosition - lateralPosition).magnitude;

            if (distance >= stepOffset)  //移动距离超出我们规定的一步距离后
            {
                if (m_footsteps.ContainsKey(m_player.groundHit.collider.tag))
                {
                    PlayRandomClip(m_footsteps[m_player.groundHit.collider.tag]);
                }
                else
                {
                    PlayRandomClip(defaultFootsteps);
                }
                m_lastLateralPosition = lateralPosition;
            }
        }
    }
}
