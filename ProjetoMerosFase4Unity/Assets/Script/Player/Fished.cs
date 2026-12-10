using UnityEngine;

public class Fished : MonoBehaviour
{
    [SerializeField]
    private Gravity gravityScript;
    [SerializeField]
    private MovePlayer movePlayer;
    public bool pego;
    private Transform col;
    public float x,y;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Anzol") && !false)
        {
            Destroy(gameObject.GetComponent<Rigidbody2D>());
            gravityScript.enabled = false;
            movePlayer.enabled = false;
            pego = true;
            col = collision.gameObject.transform;
        }
    }
    void Update()
    {
        if(!pego){return;}
        if(pego){
            Vector3 point = new Vector3(col.position.x + x,col.position.y + y, col.position.z);
            transform.position = point;
        }
        
        
    }
}
