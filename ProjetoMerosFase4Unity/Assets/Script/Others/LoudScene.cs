using UnityEngine;
using UnityEngine.SceneManagement;

public class LoudScene : MonoBehaviour
{
    public string scene;
    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(scene);
        }
    }
}
