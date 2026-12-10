using UnityEngine;

public class GetRotation : MonoBehaviour
{
    public Transform player, mouse;
    private float playerScale, lastScale;
    public MeroFollow meroFollow;

    void Start()
    {
        playerScale = player.localScale.x;
        lastScale = playerScale;
    }

    void Update()
    {
        playerScale = player.localScale.x;
        if(playerScale != lastScale)
        {
            meroFollow.ChangeDirection();
            mouse.localScale = new Vector3(mouse.localScale.x * -1, mouse.localScale.y, 1);
        }
        lastScale = playerScale;
    }
}
