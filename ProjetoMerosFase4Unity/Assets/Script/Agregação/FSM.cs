using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FSM : MonoBehaviour
{
    public enum MeroEstados
    {
        Movement,//vagar
        Start_Return,//seleção sexual e retorno
        SpawningAscent,//subida
        Spawning,// desova
    }
    [Header("States")]
    public MeroEstados EstadoAtual = MeroEstados.Movement;
    
    [Header("Scripts")]
    [SerializeField] private Sex sex;
    [SerializeField] private Movement movement;
    [SerializeField] private SpawningAscent spawningAscent;
    [SerializeField] private SpawningCall spawningCall;
    [SerializeField] private Event eventMateChoice;
    [SerializeField] private MeroFollow meroFollow;
    [SerializeField] private EventSpawning eventSpawning;
    [SerializeField] private AmountAtraction amountAtraction;
    [SerializeField] private GameObject Space;
    [SerializeField] private UnityEngine.UI.Image Clock;
    [Space(10)]
    [Tooltip("Speed In Attraction Moment")]
    public float _speed;
    private Vector3 startReproducy = new Vector3(0f,0f,0f);
    private NavMeshAgent nav;
    private float distance;
    private bool allow;
    private float distanceForQuickTime;
    
    private bool ready = false;
    public bool Return = false;
    public bool ExitReproduce;
    public bool justOneFish;
    [SerializeField]
    private Transform spawingFinal;
    public ParticleSystem bolhas;
    public ParticleSystem love;
    public bool StartLove;
    public bool bolha;
    void Awake()
    {
        sex = GetComponent<Sex>();
        nav = GetComponent<NavMeshAgent>();
    }
    private void Start()
    {
        SetEstados(MeroEstados.Movement);
    }

    private void Update()
    {
        if(ExitReproduce && GameEvents.Instance != null )
           GameEvents.Instance.AscentReproduceExit(this.gameObject);
        switch (EstadoAtual)
        {
            case MeroEstados.Movement:

                movement.Control();
                if (sex.genero == Sex.Genero.Femea)
                {
                    if(1 != amountAtraction.amount)
                        spawningCall.Control();
                    if(allow)
                    {
                        SetEstados(MeroEstados.Start_Return);
                        Return = false;
                        amountAtraction.Formation(1);
                    }
                }
                break;
            case MeroEstados.Start_Return:

                attraction();
                if (distance < 1f)
                {
                    if(Return)
                    {//Termino
                        allow = false;
                        transform.rotation = Quaternion.Euler(0, 0, 0);
                        spawningAscent.ResetOptions();//Reseta o timeZZ e direction
                        nav.enabled = Return;
                         Return = !Return;
                        SetEstados(MeroEstados.Movement);
                    }else
                    {//Encontro
                        eventMateChoice.Reloud(transform);
                        transform.rotation = Quaternion.Euler(0, 0, 0);
                        nav.enabled = Return;
                        if(eventMateChoice.end) {
                            Return = !Return;
                            SetEstados(MeroEstados.SpawningAscent); 
                        }
                    }
                }

                break;
            case MeroEstados.SpawningAscent:
                AscentEnter();
                spawningAscent.Control();
                if(spawningAscent.spawingStart)
                {
                    SetEstados(MeroEstados.Spawning); 
                    ExitReproduce = true;
                    spawningAscent.spawingStart = false;
                }   
                break;
            case MeroEstados.Spawning:
                if(!StartLove){
                    eventSpawning.traffic = true;
                    StartLove = true;
                } 
                if(eventSpawning.end){
                if(bolha){
                Instantiate(bolhas, transform);
                Instantiate(love, transform);
                meroFollow.FollowExit(null);
                bolha = false;
                SetEstados( FSM.MeroEstados.Start_Return);
                }
                }

                break;
 
        }
    }
    public void AllowLove()
    {allow = true;}
    public void SetEstados(MeroEstados novoEstado){EstadoAtual = novoEstado;}
    public void AscentEnter(){GameEvents.Instance.AscentReproduceEnter(this.gameObject);}
    void attraction()
    {
        float strength = _speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, startReproducy, strength);
        distance = Vector3.Distance(transform.position, startReproducy);
    }
}