using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoLaranja : MonoBehaviour
{
    public Key TeclaDireita = Key.D;
    public Key TeclaPulo = Key.W;
    public Key TeclaEsquerda = Key.A;


    public float velocidade = 5f; // Variavel de velocidade

    public float forca_pulo = 8.5f; // Variavel do pulo (altura ~3,7; as fases foram desenhadas para isso)

    public bool usarAnimator = true;

    // Só conta como chão o contato que vem de baixo (normal apontando pra cima).
    // 0.7 ≈ superfícies até ~45° de inclinação. Lateral de plataforma não libera pulo.
    private const float NormalMinimaChao = 0.7f;

    // Objetos com tag Chao que estão embaixo da laranja agora.
    // (Usa um conjunto: sair de um Chao não tira o pulo se ainda estiver em cima de outro.)
    private readonly HashSet<Collider2D> chaoEmbaixo = new HashSet<Collider2D>();
    private bool PodePular { get { return chaoEmbaixo.Count > 0; } }

    private bool deslizando;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        if (animator == null) usarAnimator = false; //Caso a metade não tenha Animator
    }

    void Update()
    {
        // Pausado (Time.timeScale = 0) ou sem teclado: não lê input.
        if (Time.timeScale == 0f || Keyboard.current == null) return;

        float vx = 0f;
        if (Keyboard.current[TeclaDireita].isPressed)
        {
            vx = velocidade;
        }
        else if (Keyboard.current[TeclaEsquerda].isPressed)
        {
            vx = -velocidade;
        }
        rb.linearVelocityX = vx;

        bool pulou = false;
        if (PodePular && Keyboard.current[TeclaPulo].wasPressedThisFrame)
        {
            rb.linearVelocityY = forca_pulo;
            pulou = true;
            Sons.Pulo();
        }

        if (vx != 0) sprite.flipX = vx > 0;

        bool noChao = PodePular && rb.linearVelocityY <= 0.01f;

        AtualizarDeslizando(noChao && vx != 0);

        if (usarAnimator)
        {
            if (pulou) animator.SetTrigger("Jump");
            animator.SetBool("IsGrounded", noChao);
            animator.SetFloat("Speed", Mathf.Abs(vx));
        }
    }

    void AtualizarDeslizando(bool agora)
    {
        if (agora == deslizando) return; // só avisa quando muda
        deslizando = agora;
        Sons.Deslizando(this, deslizando);
    }

    void OnDisable()
    {
        // Laranja desligada/descarregada: para o som de deslizar dela.
        deslizando = false;
        Sons.Deslizando(this, false);
    }

    void OnCollisionEnter2D(Collision2D colisao) { AvaliarChao(colisao); }

    void OnCollisionStay2D(Collision2D colisao) { AvaliarChao(colisao); }

    void OnCollisionExit2D(Collision2D colisao)
    {
        chaoEmbaixo.Remove(colisao.collider);
    }

    void AvaliarChao(Collision2D colisao)
    {
        if (!colisao.gameObject.CompareTag("Chao")) return;

        bool embaixo = false;
        for (int i = 0; i < colisao.contactCount; i++)
        {
            if (colisao.GetContact(i).normal.y >= NormalMinimaChao)
            {
                embaixo = true;
                break;
            }
        }

        if (embaixo) chaoEmbaixo.Add(colisao.collider);
        else chaoEmbaixo.Remove(colisao.collider);
    }
}
