using UnityEngine;

public class Parallax : MonoBehaviour
{
   [SerializeField] private float PmaxX,PminX, PmaxY, PminY;
   [SerializeField] private float BmaxX,BminX, BmaxY, BminY;
   [SerializeField] private Transform Player;

   private float x;
   private float y;
   void Update()
   {
     OnMove();
   }
   void OnMove()
   {
      x = Player.transform.localPosition.x;
      y = Player.transform.localPosition.y;
      float movimentX = Mathf.Clamp((BmaxX * x)/PmaxX, BminX, BmaxX);
      float movimentY = Mathf.Clamp((BmaxY * y)/PmaxY, BminY, BmaxY);

      transform.localPosition = new Vector2(movimentX,movimentY);
   }
}

