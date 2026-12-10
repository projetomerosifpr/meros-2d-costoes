using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.AI;
using System;
using System.Transactions;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;

public class SpawningAscent : MonoBehaviour
{
    [Header("Destiny")]
    public Transform destinationY;
    public float SpeedEventStable;


    [Header("Moviment")]
    private float rot;
    public float velRotacao;
    [Range(0f, 1f)]
    public float smoothTime;
    public float speed;
    [Header("ZigZag")]
    [SerializeField]
    private float direction;
    public float _frequency = 1.0f;
    public float _amplitude;
    public float timeZZ;

    private Vector2 pos;
    private Vector3 axis;
    public float _time;
    private TrailRenderer line;
    public bool spawingStart = false;
    public float distanceFinal;
    public float scaleX,scaleY;

    void Awake()
    {
        line = GetComponent<TrailRenderer>();
    }
    private void Start()
    {
        axis = transform.right;
    }
    public void Control()
    {
        Flip();
        distanceFinal = Vector3.Distance(destinationY.position, transform.position); 
    
        if (distanceFinal > 1)
        {
            //movimento
            ZigzagMovement();
        }else if(distanceFinal <= 1)
        {
            Debug.Log("terminou");
            //parada
            float atualZ = transform.eulerAngles.z;
            rot = Mathf.SmoothDampAngle(atualZ, 0 * transform.localScale.x, ref velRotacao, smoothTime);
            transform.position = Vector3.MoveTowards(transform.position, destinationY.position, SpeedEventStable);
            transform.rotation = Quaternion.Euler(0, 0, rot);
            spawingStart = true;
        }
    }

    void Flip()
    {
        if (direction <= -0.99f)
        {
            transform.localScale = Vector3.MoveTowards(transform.localScale, new Vector3(scaleX,scaleY,1), _time);
        }
        else if (direction >= 0.99f)
        {
            transform.localScale = Vector3.MoveTowards(transform.localScale, new Vector3(-scaleX,scaleY, 1), _time);
        }
    }
    void ZigzagMovement()
    {
        timeZZ += Time.deltaTime;
        Vector2 mov = pos + Vector2.up * (timeZZ * speed);
        direction = Mathf.Sin(timeZZ * _frequency);
        mov += (Vector2)axis.normalized * direction * _amplitude;
        transform.position = mov;
    }
    public void ResetOptions()
    {
        timeZZ = 0f;
        direction = 0f;
    }
}

