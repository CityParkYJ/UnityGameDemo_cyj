using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glider : MonoBehaviour
{
    protected Player m_player;
    protected AudioSource m_audio;

    public TrailRenderer[] trails;  //两个轨道特效
    public float scaleDuration = 0.7f;  //展开滑翔伞所需的时间
    
    [Header("Audio Source")] 
    public AudioClip openAudio;
    public AudioClip closeAudio;

    protected virtual void InitializePlayer()
    {
        if (!m_player)
        {
            m_player = GetComponentInParent<Player>();
        }
    }

    protected virtual void InitializeAudio()
    {
        if (!TryGetComponent(out m_audio))
        {
            m_audio = gameObject.AddComponent<AudioSource>();
        }
    }

    protected virtual void InitializeCallbacks()
    {
        //监听滑翔伞状态，以打开或者关闭滑翔伞及播放对应的音效
        m_player.playerEvents.onGlidingStart.AddListener(ShowGlider);
        m_player.playerEvents.onGlidingStop.AddListener(HideGlider);
    }

    protected virtual void InitializeGlider()
    {
        SetTrailsEmitting(false);
        transform.localScale = Vector3.zero;
    }
    
    protected void Start()
    {
        InitializePlayer();
        InitializeAudio();
        InitializeCallbacks();
        InitializeGlider();
    }

    protected virtual void ShowGlider()
    {
        //打开滑翔伞，用协程实现动画，不然会卡住
        StopAllCoroutines();
        StartCoroutine(ScaleGliderRoutine(Vector3.zero, Vector3.one));
        SetTrailsEmitting(true);
        m_audio.PlayOneShot(openAudio);
    }
    
    protected virtual void HideGlider()
    {
        //用协程实现动画，不然会卡住
        StopAllCoroutines();
        StartCoroutine(ScaleGliderRoutine(Vector3.one, Vector3.zero));
        SetTrailsEmitting(false);
        m_audio.PlayOneShot(closeAudio);
    }

    protected virtual void SetTrailsEmitting(bool value)
    {
        if(trails == null) return;

        foreach (var trail in trails)
        {
            trail.emitting = value;
        }
    }

    //插值缩放滑翔伞
    protected IEnumerator ScaleGliderRoutine(Vector3 fromScale, Vector3 toScale)
    {
        float time = 0f;
        transform.localScale = fromScale;

        while (time < scaleDuration)
        {
            transform.localScale = Vector3.Lerp(fromScale, toScale, time / scaleDuration);
            time += Time.deltaTime;
            yield return null;
        }
        transform.localScale = toScale;
    }
}
