using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using FMODUnity;
using UnityEngine.Rendering.UI;

public class FishnetWater : MonoBehaviour
{
    public MoveRede move;
    Rigidbody2D rb;
    public float moveMin, moveMax;
    public bool colWater = false;
    private bool pedra = false;
    [SerializeField] private EventReference WaterSplash;
    public bool faseOne;
    public bool noStop;
    public float resetVelocity;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        move = GetComponent<MoveRede>();
    }
    private void FixedUpdate()
    {
        if(faseOne)
        {
             rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(0, 0);
        }
        else{
        if (colWater && !pedra)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(0, resetVelocity);
            colWater = false;
        }
        if (transform.position.y <= move.Player.transform.position.y && !noStop)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(0, 0);
            this.enabled = false;
        }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 4 && !colWater)
        {
            RuntimeManager.PlayOneShot(WaterSplash, transform.position);
            colWater = true;
        }
        if(collision.gameObject.layer == 6)
        {
            pedra = true;
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(0, 0);
        }
    }
}
