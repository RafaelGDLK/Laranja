using TMPro;
using UnityEngine;

// Texto do tutorial no cenário. Aparece/some suavemente conforme o momento,
// para o jogador não receber tudo de uma vez.
[RequireComponent(typeof(TMP_Text))]
public class DicaTutorial : MonoBehaviour
{
    public enum Quando
    {
        Sempre,            // objetivo da fase
        LaranjaPerto,      // alguma laranja dentro do raio de 'centro'
        UmaLaranjaNaCesta  // só uma metade na cesta: "agora a outra"
    }

    public Quando quando = Quando.Sempre;

    [Header("LaranjaPerto")]
    public Vector2 centro;
    public float raio = 2.5f;
    [Tooltip("Some de vez depois que a laranja sai do raio (ex.: controles no início).")]
    public bool someDepoisDeSair;

    [Header("Ordem")]
    [Tooltip("Só aparece depois que esta outra dica já sumiu de vez.")]
    public DicaTutorial depoisDe;

    [Header("Referências")]
    public Transform[] laranjas;
    public Cesta cesta;

    public float velocidadeFade = 4f;

    public bool Dispensada { get; private set; }

    private TMP_Text texto;
    private float alpha;
    private bool jaFoiVista;

    void Awake()
    {
        texto = GetComponent<TMP_Text>();
        alpha = Mostrar() ? 1f : 0f; // começa já no estado certo, sem piscar
        texto.alpha = alpha;
    }

    void Update()
    {
        alpha = Mathf.MoveTowards(alpha, Mostrar() ? 1f : 0f, velocidadeFade * Time.deltaTime);
        texto.alpha = alpha;
    }

    bool Mostrar()
    {
        if (Dispensada) return false;
        if (depoisDe != null && !depoisDe.Dispensada) return false;

        switch (quando)
        {
            case Quando.LaranjaPerto:
                bool perto = AlgumaLaranjaPerto();
                if (perto) jaFoiVista = true;
                else if (someDepoisDeSair && jaFoiVista) { Dispensada = true; return false; }
                return perto;

            case Quando.UmaLaranjaNaCesta:
                return cesta != null && cesta.LaranjasDentro == 1;

            default:
                return true;
        }
    }

    bool AlgumaLaranjaPerto()
    {
        if (laranjas == null) return false;
        foreach (Transform t in laranjas)
            if (t != null && Vector2.Distance(t.position, centro) <= raio) return true;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (quando != Quando.LaranjaPerto) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(centro, raio);
    }
}
