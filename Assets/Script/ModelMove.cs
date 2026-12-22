using UnityEngine;
using System;
using System.Collections;

public class ModelMove : MonoBehaviour
{
    public Transform target;

    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnAnimatorIK()
    {
        if(anim != null)
        {

            anim.SetLookAtWeight(1);

        }
    }
}
