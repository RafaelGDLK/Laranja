using UnityEngine;
using UnityEngine.SceneManagement;


public class Cronometro : MonoBehaviour
{
    public float tempo = 30f;
    private bool jogoAcabou;

    void Update()
    {
        if (!jogoAcabou)
        {
            tempo = tempo - Time.deltaTime;
        }

        if (tempo <= 0)          // QUANDO: o tempo acabou
        {
            PerderJogo();
        }
    }

    public void PararTempo()
    {
        jogoAcabou = true;
    }

    public void PerderJogo()     // O QUE: perder, uma vez só
    {
        if (!jogoAcabou)
        {
            jogoAcabou = true;
            Debug.Log("Derrota");
            SceneManager.LoadScene("Derrota");
        }
    }
}