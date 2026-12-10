using UnityEngine;
using UnityEngine.InputSystem;

public class EventSpawning : MonoBehaviour
{
    public float time;
    public float discontTime;
    public bool end = false;
    [SerializeField] private GameObject Heart;
    [SerializeField] private  UnityEngine.UI.Image Love;
    public InputAction action;
    public bool traffic = false;
    public GameObject BlueButton;

    private void Start()
    {
        action  = InputSystem.actions.FindAction("Keep");
    }
    public void Update()
    {
        if(end)
        {
            traffic = false;
            discontTime = 0f;
            Love.fillAmount = 1;
        }
        if(!traffic)
        {
            end = false;
            return;
        }
        if(traffic)
        {
            discontTime += Time.deltaTime;
            float amount = time - discontTime;
            if(time >= 0f || end == false)
            {
                BlueButton.SetActive(true);
                Heart.SetActive(true);
                Love.fillAmount = amount / time;
            }else
            {
                Heart.SetActive(false);
            }
            if(action.WasPressedThisFrame())
            {
                end = true;
                BlueButton.SetActive(false);
                Heart.SetActive(false);
            }
        }
    }
}
