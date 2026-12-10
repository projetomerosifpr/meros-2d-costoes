using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MeroFollow : MonoBehaviour
{
    public InputActionAsset input;
    public InputAction action;
    [SerializeField] private GameObject id;
    public float dinx,diny, speed;
    public float _frequency = 1.0f;
    public float _amplitude;
    public float time;
    private SpriteRenderer sprite;
    public int layer_bigger, layer_smaller;
    public float time_start;
    public float time_receives;
    public bool follow;
    public bool loss = false;
    public float scaleX,scaleY;
    public float changeDir;
    public bool isFollowing;
    public GameObject BlueButton;

    private void OnEnable()
    {
        input.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        input.FindActionMap("Player").Disable();
    }
    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
      time_receives = time_start;
      action  = InputSystem.actions.FindAction("Keep");
      GameEvents.Instance.OnAscentReproduceEnter += FollowEnter;
    }

        //GameEvents.Instance.AscentReproduceExit(this.gameObject);
    
    private void FollowEnter(GameObject id)
    {
            isFollowing = true;
            time_receives-= Time.deltaTime;
            if(action.WasPressedThisFrame())
            {
                changeDir = 0;
            }
            if(changeDir < 2)
            {
                time += Time.deltaTime;
                float x = id.transform.localScale.x >= 1 ? dinx * -1 : dinx;
                float y = Mathf.Cos(_frequency * time) * _amplitude;
                transform.localScale = new Vector3(scaleX * Mathf.Sign(id.transform.localScale.x), scaleY, 1f);
                Vector3 id_pos = new Vector3(
                Mathf.MoveTowards(transform.position.x, id.transform.position.x + x, speed), id.transform.position.y + y, id.transform.position.z);
                transform.position = id_pos;
                if(y >= (_amplitude - 0.1f)) sprite.sortingOrder = layer_bigger;
                if(y <= ((_amplitude * -1) + 0.1f)) sprite.sortingOrder = layer_smaller;
            }
            else if(time_receives <= 0f)
            {
                GameEvents.Instance.OnAscentReproduceExit += FollowExit;
                id.GetComponent<FSM>().ExitReproduce= true;
                FSM state = id.GetComponent<FSM>();
                state.SetEstados( FSM.MeroEstados.Start_Return);
            }
            if(changeDir >= 2)
            { 
                GameEvents.Instance.OnAscentReproduceExit += FollowExit;
                id.GetComponent<FSM>().ExitReproduce = true;
                FSM state = id.GetComponent<FSM>();
                state.SetEstados( FSM.MeroEstados.Start_Return);
                changeDir = 0;
            }
            if(changeDir > 0)
            {
                BlueButton.SetActive(true);
            }
            else
            {
                BlueButton.SetActive(false);
            }
    }

    public void FollowExit(GameObject id)
    {
        isFollowing = false;
        //pedir mudança de estado
        time_receives = time_start;
        //state.SetEstados( FSM.MeroEstados.Start_Return);
        //id.GetComponent<SpawningCall>().enabled = true;
    }

    public void ChangeDirection()
    {
        if(isFollowing)
        {
            changeDir++;
        }
    }

    public bool returnFollow()
    {
        return isFollowing;
    }
}
