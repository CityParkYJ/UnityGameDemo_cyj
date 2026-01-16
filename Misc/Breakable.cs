using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

//挂载该脚本的物体能被打烂\
[RequireComponent(typeof(Collider),typeof(AudioSource))]
public class Breakable : MonoBehaviour
{
    public GameObject display;  //就是指箱子本身这个模型
    public AudioClip breakClip;
    public bool hazardCanBreak;
    
    protected Collider m_collider;
    protected AudioSource m_audioSource;
    protected Rigidbody m_rigidbody;
    
    public bool broken { get; protected set; }
    
    public UnityEvent OnBreak;
    
    public virtual void Break()
    {
        //没被打烂才能打烂
        if (!broken)
        {
            //有刚体的时候开启Kinematic，让物体不受物理引擎控制，只能通过脚本直接修改其Transform来移动
            if (m_rigidbody)
            {
                m_rigidbody.isKinematic = true;
            }
            broken = true;
            display.SetActive(false);  //让箱子模型消失
            m_collider.enabled = false;
            m_audioSource.PlayOneShot(breakClip);
            OnBreak?.Invoke();
        }
    }
    
    protected void Start()
    {
         m_collider = GetComponent<Collider>();
         m_audioSource = GetComponent<AudioSource>();
         TryGetComponent(out m_rigidbody);
    }

    //检测碰撞固体和非固体的hazard
    protected void OnCollisionEnter(Collision other)
    {
        if (hazardCanBreak && other.collider.CompareTag(GameTags.Hazard))
        {
            Break();
        }
    }

    protected void OnTriggerEnter(Collider other)
    {
        if (hazardCanBreak && other.CompareTag(GameTags.Hazard))
        {
            Break();
        }
    }
}
