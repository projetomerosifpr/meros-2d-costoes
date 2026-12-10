using UnityEngine;

public class ScaleParticle : MonoBehaviour
{
    [SerializeField] private Vector3 futureScale = new Vector3(1f, 1f, 1f);
    [SerializeField] private float scaleSpeed;

    void Update()
    {
        transform.localScale = Vector3.MoveTowards(transform.localScale, futureScale , scaleSpeed * Time.deltaTime);
    }
}
