using UnityEngine;
using UnityEngine.SceneManagement;

public class TrocaCena : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void CarregarCena(string nomeCena)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(nomeCena);
    }

    public void SairDoJogo()
    {
        Debug.Log("Saindo");
        Application.Quit();
    }
}
