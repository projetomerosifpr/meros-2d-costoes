using UnityEngine;

public class BoatFishnet : MonoBehaviour
{
    public Transform Player;
    public GameObject Rede;
    public MoveRede moveRede;
    public GameObject QuickTimeEvent;
    private Fishnet fishnet;
    public float timer;
    public float redeTime = 3f;
    public float spawnX = 5f;
    public float spawnY = 2f;
     public float randomDistanceMax, randomDistanceMin;

    //raycast
    private int bitMero,bitPedra;
    private int 
    maskMero = 7, 
    maskPedra = 6;
    private bool vision;
    void Awake()
    {
        fishnet = Rede.GetComponent<Fishnet>();
    }
    public void RayQuest()
    {
        // 1 == true - número da layer recebe 1.
        bitMero = 1 << maskMero;
        bitPedra = 1 << maskPedra;
        // vision = true - mero na visão, = false - pedra na visão.
        vision = Physics2D.Raycast (transform.position, Player.position,Vector3.Distance(transform.position, Player.position), bitMero) 
        || !Physics2D.Raycast (transform.position, Player.position,Vector3.Distance(transform.position, Player.position), bitPedra); 
    }
    void FixedUpdate()
    {
        RayQuest();
    }
    void Update()
    {
        if (vision == true)
        { 
            //tempo para identificar o mero
            timer += Time.deltaTime;
            if(timer > redeTime)
            {
                //lançar rede
                fishnet.net(QuickTimeEvent.GetComponent<EventFishing>());
                GameObject net = Instantiate(Rede, new Vector2(transform.position.x + spawnX, transform.position.y + spawnY), Quaternion.identity);
                float front = Random.Range(randomDistanceMin, randomDistanceMax);      
                net.GetComponent<MoveRede>().transformPlayer(Player, front);
                timer = 0f;
            }
        }
        else
        {
            timer = 0f;
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.75f, 0.0f, 0.0f, 0.75f);
        Gizmos.DrawLine(transform.position, Player.transform.position);
    }
    }
