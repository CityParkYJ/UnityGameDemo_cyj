using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Floator : MonoBehaviour
{
    public float speed = 2f;
    public float amplitude = 0.5f;  //sin函数的振幅
    
    protected void LateUpdate()
    {
        //通过sin函数来算它的坐标
        float wave = Mathf.Sin(Time.time * speed) * amplitude;
        transform.position += transform.up * wave * Time.deltaTime;
    }
}
