using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.UI;

public class Fader : Singleton<Fader>
{
    public float fadeSpeed = 1.0f;  //渐变的速度
    protected Image m_image;  //渐变控制的图片

    protected override void Awake()
    {
        base.Awake();
        m_image = GetComponent<Image>();
    }

    protected virtual IEnumerator FadeOutRoutine(Action onFinished)
    {
        //调整这个图片的alpha值来达到显隐的效果
        while (m_image.color.a < 1.0f)
        {
            //如果不用协程，这里就会让程序卡住，所以用协程每帧的去改变这个图片的alpha值，不会卡住也能达到渐变效果
            Color color = m_image.color;
            color.a += fadeSpeed * Time.deltaTime;
            m_image.color = color;
            yield return null;
        }
        
        //渐变完成后，执行回调，即恢复玩家的操作
        onFinished?.Invoke();
    }

    protected virtual IEnumerator FadeInRoutine(Action onFinished)
    {
        while (m_image.color.a > 0f)
        {
            Color color = m_image.color;
            color.a -= fadeSpeed * Time.deltaTime;
            m_image.color = color;
            yield return null;
        }
        onFinished?.Invoke();
    }
    
    public void FadeOut(Action onFinished)
    {
        StopAllCoroutines();
        StartCoroutine(FadeOutRoutine(onFinished));
    }

    public void FadeIn(Action onFinished)
    {
        StopAllCoroutines();
        StartCoroutine(FadeInRoutine(onFinished));
    }
}
