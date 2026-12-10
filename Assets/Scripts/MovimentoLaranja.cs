using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoLaranja : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public Key TeclaDireita = Key.D;
    public Key TeclaPulo = Key.W;
    public Key TeclaEsquerda = Key.A;


    public float velocidade = 5f; // Variavel de velocidade

    public float forca_pulo = 7f; // Variavel do pulo

    public bool usarAnimator = true;

    private bool PodePular;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;

    void Start()
    {
        Debug.Log("ESSE É O PRINT DO C#");
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        if (animator == null) usarAnimator = false; //Caso o animator não funcione
    }

    // Update is called once per frame
    void Update()
    {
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
        }

        if (vx != 0) sprite.flipX = vx > 0;

        if (pulou) animator.SetTrigger("Jump");

        bool noChao = PodePular && rb.linearVelocityY <= 0.01f;
        animator.SetBool("IsGrounded", noChao);
        animator.SetFloat("Speed", Mathf.Abs(vx));
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Chao"))
        {
            PodePular = true;
        }


    }
    void OnCollisionExit2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Chao"))
        {
            PodePular = false;
        }
    }
}

