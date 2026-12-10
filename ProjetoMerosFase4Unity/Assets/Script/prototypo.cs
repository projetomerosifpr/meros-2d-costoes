using UnityEngine;

public class prototypo : MonoBehaviour
{
    [SerializeField]
    private Movement mov;

    // Update is called once per frame
    void Update()
    {
        mov.Control();
    }
}
