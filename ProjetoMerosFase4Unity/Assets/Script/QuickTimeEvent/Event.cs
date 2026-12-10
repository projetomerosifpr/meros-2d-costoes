using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Event : MonoBehaviour
{
    public float time;
    public float discontTime;
    public bool end = false;
    [SerializeField] private GameObject Space;
    [SerializeField] private UnityEngine.UI.Image Clock;
    public InputAction action;
    public bool traffic = false;
    private float Xscale;
    private bool start;
    public float distanceForQuickTime;
    [SerializeField] private Transform Player;
    [SerializeField] private Transform mero;
    public GameObject BlueButton;

    private void Start()
    {
        action  = InputSystem.actions.FindAction("Keep");
    }
    public void Reloud(Transform loveMero)
    {
        mero = loveMero;
        traffic = true;
    }
    public void Update()
    {
        if(end)
        {
            traffic = false;
            discontTime = 0f;
             Clock.fillAmount = 1;
        }
        if(!traffic)
        {
            end = false;
            return;
        }
        if(traffic)
        {
            if(start)
                discontTime += Time.deltaTime;
            float amount = time - discontTime;
            if(time >= 0f || end == false)
            {
                BlueButton.SetActive(true);
                Space.SetActive(true);
                if(Vector3.Distance(Player.position, mero.position) <= distanceForQuickTime)
                {
                    start = true;
                }
                if(start)
                {
                    Clock.fillAmount = amount / time;
                }
            }else
            {
                start = false;
                Space.SetActive(false);
            }
            if(action.WasPressedThisFrame() && start)
            {
                end = true;
                BlueButton.SetActive(false);
                Space.SetActive(false);
                start = false;
            }
        }
    }
}
