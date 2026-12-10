using UnityEngine;

// Condição de vitória: as DUAS metades dentro da cesta AO MESMO TEMPO.
// A cada passo de física confere onde está o centro de cada laranja agora
// (não é contador acumulado): se uma sai antes da outra entrar, não vence.
public class Cesta : MonoBehaviour
{
    [Tooltip("Trigger que cobre o interior da cesta (do fundo até a borda).")]
    public Collider2D areaDentro;

    [Tooltip("As duas metades. Se ficar vazio, procura os objetos com tag Laranja.")]
    public Rigidbody2D[] laranjas = new Rigidbody2D[2];

    public Cronometro cronometro;

    // Quantas metades estão dentro agora (usado pelo tutorial).
    public int LaranjasDentro { get; private set; }

    void Start()
    {
        if (cronometro == null) cronometro = FindAnyObjectByType<Cronometro>();
        if (!LaranjasValidas()) ProcurarLaranjas();

        if (areaDentro == null) Debug.LogError("Cesta: falta a área de dentro (areaDentro).", this);
        if (!LaranjasValidas()) Debug.LogError("Cesta: não achei as duas metades de laranja.", this);
    }

    void FixedUpdate()
    {
        if (areaDentro == null || !LaranjasValidas()) return;

        int dentro = 0;
        foreach (Rigidbody2D rb in laranjas)
        {
            if (rb.gameObject.activeInHierarchy && areaDentro.OverlapPoint(rb.worldCenterOfMass))
                dentro++;
        }
        LaranjasDentro = dentro;

        if (dentro == 2 && cronometro != null && !cronometro.JogoAcabou)
        {
            Sons.Juntando();
            cronometro.GanharJogo();
        }
    }

    // Exatamente duas laranjas diferentes.
    bool LaranjasValidas()
    {
        return laranjas != null && laranjas.Length == 2
            && laranjas[0] != null && laranjas[1] != null
            && laranjas[0] != laranjas[1];
    }

    void ProcurarLaranjas()
    {
        GameObject[] achadas = GameObject.FindGameObjectsWithTag("Laranja");
        laranjas = new Rigidbody2D[2];
        int n = 0;
        foreach (GameObject go in achadas)
        {
            Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
            if (rb == null || go.GetComponent<MovimentoLaranja>() == null) continue;
            if (n < 2 && (n == 0 || laranjas[0] != rb)) laranjas[n++] = rb;
        }
    }
}
