using UnityEngine;

public class Espremedor : MonoBehaviour
{
    public Cronometro cronometro;

    void Start()
    {
        if (cronometro == null) cronometro = FindAnyObjectByType<Cronometro>();
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.CompareTag("Laranja")) return;
        if (cronometro == null || cronometro.JogoAcabou) return; // já ganhou/perdeu

        Sons.Espremedor();
        cronometro.PerderJogo();
    }
}
