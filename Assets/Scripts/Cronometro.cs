using UnityEngine;


// Controla o tempo da fase e é o único lugar que encerra a partida
// (vitória ou derrota acontecem uma vez só, nunca as duas).
public class Cronometro : MonoBehaviour
{
    public float tempo = 30f;
    private bool jogoAcabou;

    public bool JogoAcabou { get { return jogoAcabou; } }

    // Tempo com que a fase começou (o valor do Inspector) e quanto ainda resta, de 1 a 0.
    public float TempoTotal { get; private set; }
    public float Fracao { get { return TempoTotal > 0f ? Mathf.Clamp01(tempo / TempoTotal) : 0f; } }

    void Awake()
    {
        TempoTotal = tempo;
    }

    void Update()
    {
        if (jogoAcabou) return;

        tempo = tempo - Time.deltaTime;

        if (tempo <= 0)          // QUANDO: o tempo acabou (o suco secou)
        {
            tempo = 0;
            Sons.Murchando();
            PerderJogo();
        }
    }

    public void PararTempo()
    {
        jogoAcabou = true;
    }

    public void GanharJogo()     // O QUE: vencer, uma vez só
    {
        if (!jogoAcabou)
        {
            jogoAcabou = true;
            Debug.Log("Vitoria");
            TrocaCena.Trocar("Vitoria");
        }
    }

    public void PerderJogo()     // O QUE: perder, uma vez só
    {
        if (!jogoAcabou)
        {
            jogoAcabou = true;
            Debug.Log("Derrota");
            TrocaCena.Trocar("Derrota");
        }
    }
}
