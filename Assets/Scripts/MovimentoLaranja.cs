using Unity.Collections;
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

    private bool PodePular;

    private Rigidbody2D rb;
    void Start()
    {
        Debug.Log("ESSE É O PRINT DO C#");
        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[TeclaDireita].isPressed)
        {
            rb.linearVelocityX = velocidade;
        }
        else if (Keyboard.current[TeclaEsquerda].isPressed)
        {
            rb.linearVelocityX = -velocidade;
        }
        else
        {
            rb.linearVelocityX = 0;
        }
        if (PodePular && Keyboard.current[TeclaPulo].wasPressedThisFrame)
        {
            rb.linearVelocityY = forca_pulo;
        }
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

