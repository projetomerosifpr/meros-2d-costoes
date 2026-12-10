using UnityEngine;

public class PescadorPlataforma : MonoBehaviour
{
    public float maxX, minX;
    public float speed;
    public float direction;
    public bool reproduction;
    public bool lunar;
    public bool movComplete = true;
    [SerializeField]
    private HarpoonReproduction harpoon;
    [SerializeField]
    private BoatFishnet fishNet;
    private bool stop;
    void Start()
    {
        GameEvents.Instance.OnAscentReproduceEnter += FromDayToNight;
        GameEvents.Instance.OnAscentReproduceExit += FromNightToDay;
    }
    void Update()
    {
        if(reproduction)
        {
            return;
        }
        else{
            if(harpoon.start == false)
                transform.Translate(speed * Time.deltaTime,0f,0f);
            if(transform.position.x > maxX)
                transform.eulerAngles = new Vector3(transform.rotation.x, -180, 0f);
            if(transform.position.x < minX)
                transform.eulerAngles = new Vector3(transform.rotation.x, 0f, 0f);
        }
    }
    void FromDayToNight(GameObject id)
    {
        reproduction = true;
        harpoon.enabled = false;
        transform.eulerAngles = id.transform.position.x < transform.position.x ? new Vector3(transform.rotation.x, 0f, 0f) : new Vector3(transform.rotation.x, -180, 0f);
        if(id.transform.position.x < transform.position.x && transform.position.x < maxX || id.transform.position.x > transform.position.x && transform.position.x > minX)
            transform.Translate(speed * Time.deltaTime,0f,0f);
    }
    void FromNightToDay(GameObject id)
    {
        if(movComplete)
        {

            transform.eulerAngles = id.transform.position.x < transform.position.x ? new Vector3(transform.rotation.x, -180, 0f) : new Vector3(transform.rotation.x, 0f, 0f);
            movComplete = false;

        }

        transform.position = new Vector3(Mathf.Clamp(transform.position.x, minX,maxX), transform.position.y, 0f);

        if(transform.eulerAngles.y < 0 ? transform.position.x >= minX : transform.position.x <= maxX && !stop)
        {
            transform.Translate(speed * Time.deltaTime,0f,0f);
            fishNet.enabled = true;
        }
        if(transform.eulerAngles.y == 180f  && transform.position.x <= minX || transform.eulerAngles.y == 0f && transform.position.x >= maxX)
        {
            stop = true;
            this.enabled = false;
        }
    }

}
