using UnityEngine;

public class HarpoonReproduction : MonoBehaviour
{
   private float timer;
    public float timerMax;
    private Harpoon arm;
    private Harpoon currentCode;
    BoatHarpoon my;
    public GameObject harpoon, currentHarpoon;
    [SerializeField] private float slowHarpoon;
    [SerializeField] private float ray;
    public Transform Mero;
    public bool start;
    public float UpHarpoon;

    public void Awake()
    {
        arm = harpoon.GetComponent<Harpoon>();
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if(timer >= timerMax)
        {
            if(Vector3.Distance(transform.position, Mero.position) < ray && !start)
            {
                ins(slowHarpoon);
                start = true;
            }
            else
                timer = 0;
        }
        if(start)
        {
            if(currentHarpoon.transform.position.y > transform.position.y + UpHarpoon)
            {
            start = false;
            Destroy(currentHarpoon.gameObject);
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
