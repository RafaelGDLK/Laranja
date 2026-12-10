using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Fica na cena Base (sempre aberta), então os sons continuam tocando
// mesmo quando a cena de conteúdo é trocada (ex.: som de juntar + tela de Vitória).
// Os outros scripts chamam direto: Sons.Pulo(), Sons.Juntando() etc.
public class Sons : MonoBehaviour
{
    public static Sons Instancia { get; private set; }

    [Header("Efeitos (arrastar os .wav de 'Som e Musica')")]
    public AudioClip pulo;        // Player_Laranja_Pulo
    public AudioClip juntando;    // Player_Laranja_Juntando
    public AudioClip murchando;   // Player_Laranja_Murchando
    public AudioClip espremedor;  // Cenario_Espremedor
    public AudioClip confirmar;   // UI_ConfirmarBotão
    public AudioClip deslizando;  // Player_Laranja_Deslizando (loop)

    private AudioSource fonteEfeitos;   // sons curtos (PlayOneShot)
    private AudioSource fonteDeslizando; // som em loop enquanto alguma laranja desliza

    // Quem está deslizando agora (as duas laranjas usam o mesmo loop).
    private readonly HashSet<Object> deslizandoAgora = new HashSet<Object>();

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Debug.LogWarning("Sons: já existe outro Sons aberto. Este foi desativado.");
            enabled = false;
            return;
        }
        Instancia = this;

        fonteEfeitos = gameObject.AddComponent<AudioSource>();
        fonteEfeitos.playOnAwake = false;

        fonteDeslizando = gameObject.AddComponent<AudioSource>();
        fonteDeslizando.playOnAwake = false;
        fonteDeslizando.loop = true;
        fonteDeslizando.clip = deslizando;
    }

    void OnEnable()
    {
        if (Instancia == null) Instancia = this; // caso seja reativado
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
        if (Instancia == this) Instancia = null;
    }

    void Start()
    {
        // Cenas abertas antes da Base (ex.: fase aberta direto no editor).
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene cena = SceneManager.GetSceneAt(i);
            if (cena.isLoaded) LigarBotoes(cena);
        }
    }

    void Update()
    {
        // Para o loop no pause (Time.timeScale = 0) e quando ninguém desliza.
        deslizandoAgora.RemoveWhere(quem => quem == null); // laranja destruída na troca de cena
        bool tocar = deslizandoAgora.Count > 0 && Time.timeScale > 0f && fonteDeslizando.clip != null;

        if (tocar && !fonteDeslizando.isPlaying) fonteDeslizando.Play();
        else if (!tocar && fonteDeslizando.isPlaying) fonteDeslizando.Stop();
    }

    // ---------- Chamadas pelos scripts ----------
    public static void Pulo() { if (Instancia != null) Instancia.Tocar(Instancia.pulo); }
    public static void Juntando() { if (Instancia != null) Instancia.Tocar(Instancia.juntando); }
    public static void Murchando() { if (Instancia != null) Instancia.Tocar(Instancia.murchando); }
    public static void Espremedor() { if (Instancia != null) Instancia.Tocar(Instancia.espremedor); }
    public static void Confirmar() { if (Instancia != null) Instancia.Tocar(Instancia.confirmar); }

    // Cada laranja avisa quando começa/para de deslizar.
    public static void Deslizando(Object quem, bool ativo)
    {
        if (Instancia == null || quem == null) return;
        if (ativo) Instancia.deslizandoAgora.Add(quem);
        else Instancia.deslizandoAgora.Remove(quem);
    }

    // Sem Base aberta (primeiro frame de uma fase aberta sozinha) os estáticos acima não fazem nada.
    // Clip não arrastado no Inspector: só ignora.
    private void Tocar(AudioClip clip)
    {
        if (clip == null) return;
        fonteEfeitos.PlayOneShot(clip);
    }

    // ---------- Som de clique em todos os botões ----------
    // Liga o som automaticamente em todo Button das cenas carregadas,
    // inclusive os desativados (painel de Pause/Opções). Não precisa mexer no On Click.
    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        LigarBotoes(cena);
    }

    private static void LigarBotoes(Scene cena)
    {
        foreach (GameObject raiz in cena.GetRootGameObjects())
        {
            foreach (Button botao in raiz.GetComponentsInChildren<Button>(true))
            {
                botao.onClick.RemoveListener(Confirmar); // evita ligar duas vezes
                botao.onClick.AddListener(Confirmar);
            }
        }
    }
}
