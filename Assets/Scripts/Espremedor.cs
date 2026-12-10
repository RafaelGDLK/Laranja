using System.Collections;
using UnityEngine;

public class Espremedor : MonoBehaviour
{
    [Header("Derrota")]
    public string nomeClipDerrota = "Espremedor Derrota";
    public int repeticoes = 3;
    public float tempoExtra = 0.3f;

    public Cronometro cronometro;
    private Animator animator;
    private bool ativo = true;

    void Start()
    {
        cronometro = FindAnyObjectByType<Cronometro>();
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!ativo || !outro.CompareTag("Laranja")) return;

        ativo = false;
        outro.gameObject.SetActive(false);
        animator.SetTrigger("Derrota");
        StartCoroutine(SequenciaDerrota());
    }

    IEnumerator SequenciaDerrota()
    {
        float espera = DuracaoDoClip(nomeClipDerrota) * repeticoes + tempoExtra;
        yield return new WaitForSeconds(espera);
        cronometro.PerderJogo();
    }

    float DuracaoDoClip(string nome)
    {
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
            if (clip.name == nome) return clip.length;

        Debug.LogWarning("Clip '" + nome + "' não encontrado. Usando 1s.");
        return 1f;
    }

}
