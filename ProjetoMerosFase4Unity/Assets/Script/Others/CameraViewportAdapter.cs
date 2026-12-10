using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraViewportAdapter : MonoBehaviour
{
    // A proporção que você usou para desenhar seu jogo (ex: 16:9 = 1.778)
    [SerializeField] private float targetAspect = 16f / 9f;
    
    private Camera cam;
    private int lastWidth;
    private int lastHeight;

    void Awake()
    {
        cam = GetComponent<Camera>();
        AdjustCamera();
    }

    void Update()
    {
        // Monitora se a resolução mudou durante a inicialização ou gameplay
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            AdjustCamera();
        }
    }

    void AdjustCamera()
    {
        // Salva a resolução atual para evitar recalcular sem necessidade
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        // Proporção atual da tela do dispositivo
        float currentAspect = (float)Screen.width / Screen.height;
        
        // Quanto a tela atual é diferente da tela ideal
        float scaleHeight = currentAspect / targetAspect;

        // Se a tela atual for mais "larga/comprida" que o alvo
        if (scaleHeight < 1.0f)
        {  
            Rect rect = cam.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            cam.rect = rect;
        }
        else // Se for mais alta
        {
            float scaleWidth = 1.0f / scaleHeight;
            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            cam.rect = rect;
        }
    }
}