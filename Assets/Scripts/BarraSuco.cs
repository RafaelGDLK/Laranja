using UnityEngine;

// Barra de suco no topo da tela: esvazia conforme o Cronometro corre.
// Quando chega a zero o suco secou e as laranjas murcham (derrota pelo Cronometro).
public class BarraSuco : MonoBehaviour
{
    public Cronometro cronometro;

    [Tooltip("Retângulo do suco dentro da moldura. O script encolhe a borda direita dele.")]
    public RectTransform suco;

    [Tooltip("Largura interna da moldura em pixels da arte: o suco diminui de pixel em pixel, como a arte.")]
    public int pixelsDeLargura = 57;

    void Start()
    {
        if (cronometro == null) cronometro = FindAnyObjectByType<Cronometro>();
    }

    void Update()
    {
        if (cronometro == null || suco == null) return;

        // Arredonda para cima: a barra só fica vazia quando o tempo acaba de verdade.
        float cheio = Mathf.Ceil(cronometro.Fracao * pixelsDeLargura) / pixelsDeLargura;

        Vector2 max = suco.anchorMax;
        if (Mathf.Approximately(max.x, cheio)) return;
        max.x = cheio;
        suco.anchorMax = max;
    }
}
