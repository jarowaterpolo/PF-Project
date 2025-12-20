using Unity;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

[Serializable]
public class Instuction
{
    public Vector3 TargetPos;
    public float duration;
}

public class Patrol : MonoBehaviour
{
    public List<Instuction> Instructions;
    private int currentInstruction;
    private float timer;
    
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (currentInstruction < Instructions.Count)
        {   
            FollowInstuctions();
        }
        else
        {
            currentInstruction = 0;
        }
    }

    void FollowInstuctions()
    {
        timer += Time.deltaTime;

        rb.MovePosition(Vector3.Lerp(gameObject.transform.position, Instructions[currentInstruction].TargetPos, Instructions[currentInstruction].duration));

        if (timer >= Instructions[currentInstruction].duration) 
        {
            timer = 0;

            currentInstruction++;
        }
    }
}
