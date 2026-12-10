using UnityEngine;
using UnityEngine.SceneManagement;

public class Harpoon : MonoBehaviour
{
    public Transform Barco;
    public Transform Mero;
    Vector3 direction;
    public float speed;
    Rigidbody2D rb;
    public bool 
    pescou = false,
    puxando = false;
    public float timerD;
    public string sceneM;
    public float downHarpoon;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    public void PlayerScene(Transform Mero, Transform Barco)
    {
        // Posições do Mero e do Barco
        this.Mero = Mero;
        this.Barco = Barco;
    }
    public void Start()
    {
        // Alvo Mero
        Pesca(Mero);
        float rot = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rot);
    }
    
    void OnCollisionEnter2D(Collision2D col)
    {
        // Mero é acertado, Mero vai ser puxado.
        if (col.gameObject.CompareTag("Player"))
        {
            pescou = true;
        }
        // Pesca concluída.
        // Atingiu uma pedra.
        if(col.gameObject.layer == 6)
        {
           // Destroy(gameObject);
           Pesca(Barco);
           pescou = false;
           puxando = false;
        }
    }
    public void Pesca(Transform move)
    { 
        //direção do movimento
        Vector2 Gobject = new Vector2(move.position.x, move.position.y);
        direction = (Gobject - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * speed, direction.y * speed);
    }
    void  Update()
    {

        //tempo de vida
        if (pescou == true || puxando == true)
        {
            timerD += Time.deltaTime;
        }
        //direção - Barco
        if(transform.position.y < Mero.position.y - downHarpoon)
        {
            Pesca(Barco);
           pescou = false;
           puxando = false;
        }
        if(pescou == true)
        {
                Pesca(Barco);
                puxando = true;
                pescou = false;
        }
        // Fim
        if (timerD >= 10f) 
        {
            Destroy(gameObject);
        }
        if (transform.position.y >= Barco.position.y -1 && puxando)
        {
            Destroy(gameObject);
            SceneManager.LoadScene(sceneM);
        }
    }

    public void Init(float velocityharpoon)
    {
        speed = velocityharpoon;
    }
}
