using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    public InputActionAsset input;
    public InputAction pause;
    public GameObject PainelPause;
    public string sceneM;

    private void OnEnable()
    {
        input.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        input.FindActionMap("Player").Disable(); 
    }
    void Awake()
    {
         pause = InputSystem.actions.FindAction("Pause");
    }
    void Update(){
        if(pause.WasPressedThisFrame())
        {
            PainelPause.SetActive(true);
            Time.timeScale = 0f;
        }
    }
    public void DesPause()
    {
        PainelPause.SetActive(false);
        Time.timeScale = 1f;
    }
    public void Menu()
    {
        SceneManager.LoadScene(sceneM);
        Time.timeScale = 1f;
    }
}
