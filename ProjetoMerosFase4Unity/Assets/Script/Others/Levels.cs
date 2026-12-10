using UnityEngine;

public class Levels : MonoBehaviour
{
   public static int levelsUnlocked;

   public static void NewLevelup(int a)
   {
        levelsUnlocked = a;
   }
}
