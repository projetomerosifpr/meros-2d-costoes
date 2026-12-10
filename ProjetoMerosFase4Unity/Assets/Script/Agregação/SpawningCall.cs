using Unity.VisualScripting;
using UnityEngine;

public class SpawningCall : MonoBehaviour
{
    public float RandomTimeDesova, max, min;
    public bool Allow = false;
    public bool startRandom;
    [SerializeField] private FSM fsm;
    public void RandomTime()
    {
        //Intervalo entre Desovas
        RandomTimeDesova = Random.Range(max, min);
    }
    public void RandomDesova()
    {
        //Permissão para Ritual
        Allow = Random.value < 0.5f;
        if(Allow)
        {
            fsm.AllowLove();
            startRandom = true;
            RandomTime();
            Allow = false;
        }
        
    }
    public void Control()
    {
        if (startRandom)
        {
            RandomTime();
            startRandom = false;
        }
        if (RandomTimeDesova >= 0)
        {
            RandomTimeDesova -= Time.deltaTime;
        }
        else {RandomDesova();}
    }
}
