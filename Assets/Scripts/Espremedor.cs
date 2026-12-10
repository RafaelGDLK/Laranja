using UnityEngine;

public class Espremedor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Cronometro cronometro;

    void Start()
    {
        cronometro = FindAnyObjectByType<Cronometro>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Laranja"))
        {
            cronometro.PerderJogo();
        }

    }
}
