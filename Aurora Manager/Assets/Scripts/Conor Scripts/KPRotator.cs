using System;
using TMPro;
using UnityEngine;
using Map;

public class KPRotator : MonoBehaviour
{
    [SerializeField]
    private GameObject particle;
    private Rigidbody2D rb2d;
    [SerializeField][Range(0,9)]
    public float KPIndex = 4;

    [SerializeField][Range(0, 90)]
    private float MaxRotation = 45;

    [SerializeField]
    private float speed = 1;


    [SerializeField][Range(0.0f, 1.0f)]
    private float easeOutValue;

    private float currentMaxZRotation;
    private Quaternion targetRotation,startRotation;
    private float alpha = 0f;
    private bool _flip;
    private float slowdown = 1;
    [SerializeField]
    private float slowdownFactor = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        KPIndex = GameData.KPI;
        currentMaxZRotation = MapClass.map(0, 9, 0, MaxRotation, KPIndex);
        targetRotation = Quaternion.Euler(0, 0, currentMaxZRotation);
        rb2d = particle.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (alpha < 1f)
        {
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, Mathf.Pow(alpha, 1/easeOutValue));
            alpha += Time.fixedDeltaTime*(speed/slowdown);
            if(alpha > 0.9f)
            {
                slowdown += Time.fixedDeltaTime*slowdownFactor;
            }
        }
        else
        {
            startRotation = targetRotation;
            _flip = !_flip;
            targetRotation = Quaternion.Euler(0, 0, currentMaxZRotation * (_flip ? -1:1));
            alpha = 0;
            slowdown = 1;
        }
    }

    public void RelaeseBall()
    {
        //float zRoatation = transform.rotation.eulerAngles.z * Mathf.Deg2Rad;
        Debug.Log(transform.rotation.z);
        float sinValue = (float)Math.Abs(Math.Sin(transform.rotation.eulerAngles.z * Mathf.Deg2Rad));
        float cosValue = (float)Math.Abs(Math.Cos(transform.rotation.eulerAngles.z * Mathf.Deg2Rad));
        Debug.Log(sinValue);
        if(_flip)
        {
            if(transform.rotation.z > 0)
            {
                sinValue *= -1;
            }    
        }
        else
        {
            if (transform.rotation.z < 0)
            {
                sinValue *= -1;
            }
        }

        particle.transform.parent = null;
        particle.transform.rotation = Quaternion.identity;
        rb2d.bodyType = RigidbodyType2D.Dynamic;
        rb2d.AddForce(new Vector2(cosValue * (_flip ? -1 : 1), sinValue) *KPIndex,ForceMode2D.Impulse);
        this.enabled = false;
    }

    //public float map(float OldMin, float OldMax, float NewMin, float NewMax, float OldValue)
    //{

    //    float OldRange = (OldMax - OldMin);
    //    float NewRange = (NewMax - NewMin);
    //    float NewValue = (((OldValue - OldMin) * NewRange) / OldRange) + NewMin;

    //    return (NewValue);
    //}
}
