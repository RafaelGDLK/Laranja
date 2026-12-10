using UnityEngine;
using UnityEngine.SceneManagement;

public class Inicializador : MonoBehaviour
{
    void Start()
    {
        // Procura cena aberta além da Base
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene cena = SceneManager.GetSceneAt(i);
            if (cena.name != "Base")
            {
                TrocaCena.CenaAtual = cena.name;
                if (cena.name.StartsWith("Fase"))
                {
                    TrocaCena.FaseAtual = int.Parse(cena.name.Substring(4));
                }
                return; // Cena aberta = não abre o menu
            }
        }

        TrocaCena.CenaAtual = "";
        TrocaCena.Trocar("MenuDoJogo");
    }
}