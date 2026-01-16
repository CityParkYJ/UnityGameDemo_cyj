using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CheckPoint : MonoBehaviour
{
    protected Collider m_collider;
    protected AudioSource m_audio;
    public AudioClip clip;
    public Transform respawn;

    public UnityEvent OnActivate;
    
    public bool activated { get; protected set; }
    
    protected void Awake()
    {
        if (!TryGetComponent(out m_audio))
        {
            m_audio = gameObject.AddComponent<AudioSource>();
        }
        m_collider = GetComponent<Collider>();
        m_collider.isTrigger = true;
    }

    public virtual void Activate(Player player)
    {
        //未激活那就激活检查点
        if (!activated)
        {
            activated = true;
            m_audio.PlayOneShot(clip);
            player.SetRespawn(respawn.position, respawn.rotation);  //设置重生位置
            OnActivate?.Invoke();
        }
    }
    
    protected void OnTriggerEnter(Collider other)
    {
        if (!activated && other.CompareTag(GameTags.Player))
        {
            if (other.TryGetComponent(out Player player))
            {
                Activate(player);
            }
        }
    }
}
