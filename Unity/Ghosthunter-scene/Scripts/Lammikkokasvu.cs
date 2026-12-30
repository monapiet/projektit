using UnityEngine;

public class LammikkoKasvu : MonoBehaviour
{
    Vector3 tavoiteKoko;
    public float kasvunopeus = 1.5f;

    void Start()
    {
        // Tallennetaan lammikon lopullinen koko (esim. 1, 1, 1)
        tavoiteKoko = transform.localScale;
        
        // Aloitetaan lähes olemattomasta pisteestä (korkeus pidetään ennallaan)
        transform.localScale = new Vector3(0.05f, tavoiteKoko.y, 0.05f);
    }

    void Update()
    {
        // Kasvatetaan lammikkoa pehmeästi kohti lopullista kokoaan
        transform.localScale = Vector3.Lerp(transform.localScale, tavoiteKoko, Time.deltaTime * kasvunopeus);
    }
}
