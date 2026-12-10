using UnityEngine;
using UnityEngine.SceneManagement;

public class TrocaCena : MonoBehaviour
{

    // Static = Compartilhada por toda cena.
    public static string CenaAtual = "";
    
    public static int FaseAtual = 1;
    
    public static int TotalFases = 4; // Fase1 = tutorial, Fases 2-4 = comuns

    [Tooltip("Opcional. Some quando a fase atual é a última (ex.: botão Próxima Fase na Vitoria).")]
    public GameObject esconderNaUltimaFase;

    void Start()
    {
        if (esconderNaUltimaFase != null)
            esconderNaUltimaFase.SetActive(FaseAtual < TotalFases);
    }

    // Fecha cena de cima e abre a nova.
    public static void Trocar(string NomeCena)
    {
        Time.timeScale = 1;
        if (CenaAtual != "")
        {
            SceneManager.UnloadSceneAsync(CenaAtual);
        }
        SceneManager.LoadScene(NomeCena, LoadSceneMode.Additive);
        CenaAtual = NomeCena;
    }

    // Botões (On Click)
    public void CarregarCena(string NomeCena) { Trocar(NomeCena); }

    public void JogarFase(int numero)
    {
        FaseAtual = numero;
        Trocar("Fase" + numero);
    }

    public void RepetirFase() { Trocar("Fase" + FaseAtual); }
    
    public void ProximaFase()
    {
        if (FaseAtual < TotalFases) JogarFase(FaseAtual + 1);
        else Trocar("MenuDoJogo"); //Zerou o jogo
    }

    public void SairDoJogo()
    {
        Debug.Log("Saindo");
        Application.Quit();
    }
}
