using UnityEngine;
using UnityEngine.InputSystem;

public class EventFishing : MonoBehaviour
{

    public ZoomCamera zoom;
    public CameraFollow follow;

    //foi pego
    public bool eventFished;
    public float time,timeEscape;
    private InputAction input;
    public float force = 0.5f;
    public float pull = 0.1f;
    public float limitForce;
    public float limitPull;
    public float startPos;
    public float timeScale;
    public bool usedFollow = false;
    [SerializeField] private GameObject EventInterface; 
    [SerializeField] private  RectTransform imagem;
    [SerializeField] private GameObject Player;
    GameObject net;

     private void Awake()
    {
        input = InputSystem.actions.FindAction("Keep");
    }
    public void Fishing(GameObject net)
    {
        //ativar
        this.net = net;
        zoom.enabled = true;
        eventFished = true;
        follow.QuickTimeEvent();
        follow.followPlayer = true;
        Time.timeScale = timeScale;
        imagem.anchoredPosition = new Vector2(startPos, imagem.anchoredPosition.y);
    }
    private void Update()
    {
        MeroFished();
    }
    void MeroFished()
    {
        if (!eventFished) return;
        if (eventFished)
        {
            zoom.Minigame(true);
            time += Time.unscaledDeltaTime;
            EventInterface.SetActive(true);
            if(time <= timeEscape)
            {
                if(input.WasCompletedThisFrame())
                {
                    imagem.anchoredPosition = new Vector2(imagem.anchoredPosition.x + force, imagem.anchoredPosition.y);
                    if(imagem.anchoredPosition.x >= limitForce)
                    {
                        EndEvent();
                    }
                }
                if(imagem.anchoredPosition.x >= limitPull)
                {
                    imagem.anchoredPosition = new Vector2(imagem.anchoredPosition.x - pull, imagem.anchoredPosition.y);
                }
                else if(imagem.anchoredPosition.x <= limitPull)
                {
                    imagem.anchoredPosition = new Vector2(limitPull, imagem.anchoredPosition.y);
                }

            }
            if(time > timeEscape)
            {
                EndEvent();
            }
        }
    }
    void EndEvent()
    {
                imagem.anchoredPosition = new Vector2(startPos, imagem.anchoredPosition.y);
                Destroy(net); 
        EventInterface.SetActive(false);
                zoom.Minigame(false);
                follow.QuickTimeEvent();
            if(!usedFollow)
                follow.followPlayer = false;
                Time.timeScale = 1f;
                time = 0f;
                eventFished = false;
    }
}
