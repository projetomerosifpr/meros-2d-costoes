using UnityEngine;

public class Coras : MonoBehaviour
{
    [SerializeField] private float doneScaleX,doneScaleY, doneScaleZ;
    [SerializeField] private float donePositionY;
    [SerializeField] private float speedScale,speedPosition;
    [SerializeField] private bool accepted;
    [SerializeField] private float variation, amplitude;
    private RectTransform rt;
    void Awake()
    {
        rt = GetComponent<RectTransform>();
    }
    void Update()
    {
        if(!transform.parent.gameObject.activeInHierarchy)
            return;
        else
        {
            Vector3 newSca = new Vector3(doneScaleX,doneScaleY, doneScaleZ);
            Vector2 newPos = new Vector2(rt.anchoredPosition.x,donePositionY);
            if(!accepted)
            {
                transform.localScale = Vector3.MoveTowards(transform.localScale, newSca, speedScale);

                rt.anchoredPosition = Vector2.MoveTowards(rt.anchoredPosition, newPos, speedPosition);
            }

            if(Vector3.Distance(transform.localScale, newSca) < 0.01f &&  Vector3.Distance(rt.anchoredPosition, newPos) < 0.01f)
                accepted = true;
        }
        if(accepted)
        {
            float floating = Mathf.Sin(variation * Time.time) * amplitude;
            rt.anchoredPosition += new Vector2(0f, floating);
        }
    }
}
