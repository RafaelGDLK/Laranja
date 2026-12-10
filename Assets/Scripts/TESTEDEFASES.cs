using UnityEngine;
using UnityEngine.SceneManagement;

// No SistemaFase: se a fase for aberta sozinha no editor, carrega a Base junto.
public class TESTEDEFASES : MonoBehaviour
{
    private static bool carregandoBase; // evita pedir a Base duas vezes (várias fases abertas juntas)

    void Awake()
    {
        if (carregandoBase || BaseJaEstaNaLista()) return;

        carregandoBase = true;
        SceneManager.LoadScene("Base", LoadSceneMode.Additive);
    }

    // Procura pelo nome na lista de cenas. Não usa isLoaded: no começo do Play, com várias
    // cenas abertas no editor, a Base ainda não conta como "carregada" quando as fases acordam.
    static bool BaseJaEstaNaLista()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).name == "Base") return true;
        return false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { carregandoBase = false; } // Play de novo no editor sem recarregar domínio
}
