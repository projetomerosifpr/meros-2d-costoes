using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public string Fase;
    public int level;
    void OnTriggerEnter2D(Collider2D c)
    {
          Levels.NewLevelup(level);
            SceneManager.LoadScene(Fase);
    }
}
