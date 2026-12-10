using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject PainelJogar;
    [SerializeField] private GameObject PainelNarrativa;
    [SerializeField] private GameObject PainelControles;
    [SerializeField] private GameObject PainelCreditos;
    [SerializeField] private GameObject PainelVoltar;
    [SerializeField] private GameObject PainelSaibaMais;

    [SerializeField] private GameObject ButtonJogar;
    [SerializeField] private GameObject ButtonNarrativa;
    [SerializeField] private GameObject ButtonControles;
    [SerializeField] private GameObject ButtonCreditos;
    [SerializeField] private GameObject ButtonVoltar;
    [SerializeField] private GameObject ButtonSaibaMais;
    [SerializeField] private GameObject Titulo;
     public int levelsUnlocked;
    public void Jogar()
    {
        SceneManager.LoadScene("Fase1");
        Time.timeScale = 1;
    }
    public void LoadLevel2()
    {
        levelsUnlocked = Levels.levelsUnlocked;
        if(levelsUnlocked >= 2)
        {
            SceneManager.LoadScene("Fase2");
        }
    }

    public void LoadLevel3()
    {
        levelsUnlocked = Levels.levelsUnlocked;
        if(levelsUnlocked >= 3)
        {
            SceneManager.LoadScene("Reproduction");
        }
    }

    public void AbrirPainel(GameObject painel)
    {
        AtivarBotoes(false);
        painel.SetActive(true);
    }

    public void FecharPainel(GameObject painel)
    {
        painel.SetActive(false);
        AtivarBotoes(true);
    }

    void AtivarBotoes(bool p){
        Titulo.SetActive(p);
        ButtonJogar.SetActive(p);
        ButtonNarrativa.SetActive(p);
        ButtonControles.SetActive(p);
        ButtonCreditos.SetActive(p);
        ButtonVoltar.SetActive(p);
        ButtonSaibaMais.SetActive(p);
    }

    public void SairDoJogo()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBPLAYER
        Application.OpenURL(webplayerQuitURL);
#else
        Application.Quit();
#endif
    }
}
