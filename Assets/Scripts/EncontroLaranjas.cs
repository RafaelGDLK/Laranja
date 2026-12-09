using UnityEngine;
using UnityEngine.SceneManagement;


public class EncontroLaranjas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Cronometro cronometro;

    private bool EncontroLaranja;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Laranja"))
        {
            Debug.Log("VITORIA!");
            cronometro.PararTempo();
            SceneManager.LoadScene("Vitoria");
        }

    }
    void OnCollisionExit2D(Collision2D colisao)
    {

    }
}
