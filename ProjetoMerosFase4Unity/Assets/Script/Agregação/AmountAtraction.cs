 using UnityEngine;

public class AmountAtraction : MonoBehaviour
{
    public int amount;
    private int max = 1;

    public void Formation(int startReturn)
    {
            amount += startReturn;
    }
}
