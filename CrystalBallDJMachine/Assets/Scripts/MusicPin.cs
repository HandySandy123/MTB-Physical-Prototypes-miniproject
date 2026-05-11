using System;
using System.ComponentModel.Composition;
using UnityEngine;
using UnityEngine.Serialization;

public class MusicPin : MonoBehaviour
{
    public MusicDisc musicDisc;

    private Vector2 discPosition;
    [SerializeField, Range(0, 15)]
    public float R = 0.0f;
    [FormerlySerializedAs("theta")] [SerializeField, Range(0, 2*Mathf.PI)]
    public float Theta = 0.0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = Vector2.zero;
        discPosition = musicDisc.transform.position;
    }
    void Update()
    {
        var newPos = new Vector3(R * Mathf.Cos(Theta), R * Mathf.Sin(Theta));
        transform.position = Vector3.Lerp(transform.position, newPos, 0.5f * Time.deltaTime);
    }

    public void setTheta(float theta)
    {
        if (this.Theta + theta >= 2 * Mathf.PI)
        {
            this.Theta = 0;
        } else if (this.Theta + theta <= 0)
        {
            this.Theta = 2 * Mathf.PI;
        }
        else
        {
            this.Theta += theta;
        }
    }

    public void setR(float r)
    {
        if (R + r >= 5)
        {
            R = 5;
        }  else if (R + r <= 0)
        {
            R = 0;
        } else {
            R += r;
        }
    }

    public void ResetRT()
    {
        R = 0;
        Theta = 0;
    }
}
