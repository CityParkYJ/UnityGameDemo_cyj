using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//箱子扔进水里要能浮起来，需要一个浮力脚本
//要做浮力必须得有刚体组件，这与物理方面相关
[RequireComponent(typeof(Rigidbody))]
public class Buoyancy : MonoBehaviour
{
    public float force = 10f;  //浮力大小
    protected Rigidbody m_rigidbody;

    protected void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }
    
    protected void OnTriggerStay(Collider other)
    {
        //箱子在水里的时候
        if (other.CompareTag(GameTags.VolumeWater))
        {
            //箱子在水里时
            if (transform.position.y < other.bounds.max.y)
            {
                //越深则浮力越大，但有Clamp01钳制在[0,1]内
                float multiplier = Mathf.Clamp01(other.bounds.max.y - transform.position.y);
                //向上的浮力
                Vector3 buoyancy = Vector3.up * force * multiplier;
                
                m_rigidbody.AddForce(buoyancy);
            }
        }
    }
}
