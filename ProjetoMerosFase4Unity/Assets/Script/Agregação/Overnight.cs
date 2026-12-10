using UnityEngine;

public class Overnight : MonoBehaviour
{
    [SerializeField]
    private Transform Destiny;
    [SerializeField]
    private AmountAtraction amountAtraction;
    private SpriteRenderer sprite;
    private float start;
    public bool getStart;
    private float R,G,B,A;
    public float RF,GF,BF,AF;
    public float RV,GV,BV,AV;
    public bool _R,_G,_B,_A;
    private float ruleOfThreeDistance;
    private GameObject id;
    public float time;
    public bool change;
    [SerializeField]
    private GameObject win;
    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        GameEvents.Instance.OnAscentReproduceEnter += FromDayToNight;
        GameEvents.Instance.OnAscentReproduceExit += FromNightToDay;
        R = sprite.color.r;
        G = sprite.color.g;
        B = sprite.color.b;
        A = sprite.color.a;
    }
    void FromDayToNight(GameObject id)
    {
        if(!getStart)
        {
            start = Destiny.position.y - id.transform.position.y;
            this.id = id;
            getStart = true;
        }
        float distance = Destiny.position.y - id.transform.position.y;
            float MediumDistance = distance * 100f;
                ruleOfThreeDistance = Mathf.Clamp(MediumDistance / start, 0f, 100f);;
            Color trade = new Color(
            _R ? R - RGBA(R, RF, 0, 1) : R, 
            _G ? G - RGBA(G, GF, 0, 1) : G,
            _B ? B - RGBA(B, BF, 0, 1) : B,
            _A ? A - RGBA(A, AF, 0,1 ) : A);
            sprite.color = trade;
            if(sprite.color == new Color(RF,GF,BF,AF))
            {
                if(win != null)
                    win.SetActive(true);
                getStart = false;
            } 
    }
    void FromNightToDay(GameObject id)
    {
        if(getStart)
        {
            sprite.color = Color.Lerp(sprite.color,new Color(RF,GF,BF,AF), time * Time.deltaTime);
        }
        else
        {
            sprite.color = Color.Lerp(sprite.color,new Color(RV,GV,BV,AV), time * Time.deltaTime);
        }
        if(sprite.color == new Color(RF,GF,BF,AF))
        {
            if(win != null)
                    win.SetActive(true);
            getStart = false;
        }
        if(sprite.color == new Color(RV,GV,BV,AV))
        {
            if(change)
            {
                amountAtraction.Formation(-1);
                Debug.Log("FIM");
                id.GetComponent<FSM>().ExitReproduce = false;
            }
        }
    }
    float RGBA(float n, float nf, float concert, int value)
    {
        float conversion = 100f - (ruleOfThreeDistance + concert);// converter porcentagem de 100 a 0 para 0 a 100;
        float ExtremeRGBA = (n - nf) * conversion; // (o valor a ser somado/subtraido) * porcentagem de 0 a 100
        float ruleOfThreeRGBA = (ExtremeRGBA/100f) * value;// valor real de x de porcentagem comparada com 100%
        return ruleOfThreeRGBA;
    }
}
