using System.IO;
using UnityEngine;

public class BoatHarpoon : MonoBehaviour
{
    private float timer;
    public float timerMax;
    private Harpoon arm;
    private Harpoon currentCode;
    BoatHarpoon my;
    public GameObject harpoon, currentHarpoon;
    [SerializeField] private float slowHarpoon, fastHarpoon;
    public Transform Mero;

    public void Awake()
    {
        arm = harpoon.GetComponent<Harpoon>();
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if(timer >= timerMax)
        {
            if(Mero.position.x <= transform.position.x )
            {
                ins(fastHarpoon);
            }
            else
            {
                ins(slowHarpoon);
            }
        }
    }

    void ins(float harpoonSpeed)
    {
        arm.PlayerScene(Mero, transform);
        currentHarpoon = Instantiate(harpoon, new Vector2(transform.position.x, transform.position.y),
         Quaternion.identity);
        currentCode = currentHarpoon.GetComponent<Harpoon>();
        currentCode.Init(harpoonSpeed);
        timer = 0;
    }
}
