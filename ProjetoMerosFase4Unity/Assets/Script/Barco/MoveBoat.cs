using UnityEngine;

public class MoveBoat : MonoBehaviour
{
    public float speed;
    public float maxPos;
    void Update()
    {
        if(transform.position.x <= maxPos)
            transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}
