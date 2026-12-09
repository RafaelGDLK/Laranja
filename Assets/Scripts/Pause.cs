using UnityEngine;
using UnityEngine.InputSystem;



public class Pause : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool JogoEstaPausado;

    public GameObject painelPause;
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {

            if (JogoEstaPausado)
            {
                JogoEstaPausado = false;
                Time.timeScale = 1;
                painelPause.SetActive(JogoEstaPausado);
            }
            else
            {
                JogoEstaPausado = true;
                Time.timeScale = 0;
                painelPause.SetActive(JogoEstaPausado);
            }
        }
    }
}
