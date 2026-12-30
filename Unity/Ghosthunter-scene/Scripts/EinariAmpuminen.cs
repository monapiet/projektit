using UnityEngine;
using UnityEngine.InputSystem;

public class EinariAmpuminen : MonoBehaviour
{
    AudioSource audioSource;
    InputAction attackInteraktio;

    [SerializeField]
    GameObject lightningPrefab;

    [SerializeField]
    Transform gunMuzzle;
     // Estää aseen ampumasta jatkuvasti nappia pohjassa pidettäessä
    bool yksiLaukaus = true;

    void Start()
    {
        // Haetaan Shoot-input action Input Systemistä
        attackInteraktio = InputSystem.actions.FindAction("Shoot");
        // Haetaan objektin AudioSource-komponentti
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Tarkistetaan painetaanko ampumisnappia
        if (attackInteraktio.IsPressed())
        
        {
            Debug.Log("SHOOT PAINETTU");
            // Ammutaan vain kerran yhtä napinpainallusta kohden
            if (yksiLaukaus)
            {
                yksiLaukaus = false;
                // Toistetaan ampumisääni
                audioSource.Play();
                // Luodaan uusi ammus aseen piipun suulle
                Instantiate(
                    lightningPrefab,
                    gunMuzzle.position,
                    gunMuzzle.rotation);
            }
        }
        else
        {   // Nappi vapautettu, seuraava laukaus sallitaan
            yksiLaukaus = true;
        }
    }
}
