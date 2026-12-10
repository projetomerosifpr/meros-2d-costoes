using UnityEngine;

public class FishNetReproduction : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("Fundo"))
            Destroy(gameObject);
    }
}
