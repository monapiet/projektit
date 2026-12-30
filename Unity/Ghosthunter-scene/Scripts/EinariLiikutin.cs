using UnityEngine;
using UnityEngine.InputSystem;

public class EinarinLiikutin : MonoBehaviour
{   
    // Julkiset muuttujat (näkyvät Unityn Inspectorissa)
    public EinarinHealth health;
    public GameObject lightningPrefab;
    public Transform gunMuzzle;
     
    // Uuden Input Systemin syötteet
    InputAction liikeInteraktio;
    InputAction sprintInteraktio;
    InputAction ampumisInteraktio;
    InputAction hyppyInteraktio;

    // Tallentaa liikesuunnan (X = vasen/oikea, Y = eteen/taakse)
    Vector2 wasdLiike;
    // Komponentit fysiikkaa ja animaatioita varten
    Rigidbody einariFysiikka;
    Animator animator;
    AudioSource audioSource;

    bool syotteetEstetty = false;

    // [SerializeField] tuo yksityiset muuttujat säädettäviksi Unityn Inspectoriin
    [SerializeField]
    float kavelyNopeus = 5f;

    [SerializeField]
    float juoksuNopeus = 10f;

    [SerializeField]
    float kaantoNopeus = 1f;

    [SerializeField]
    float hyppyVoima = 35f;

    [Header("Äänet")]
    [SerializeField]
    AudioClip hyppyAani;

    bool LiikkuminenEstetty => health != null && (health.dead || health.kaatunut);

    void Start()
    {
        // Haetaan viittaukset saman peliobjektin komponentteihin
        health = GetComponent<EinarinHealth>();
        einariFysiikka = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        // Yhdistetään koodin muuttujat Input Systemin määritettyihin toimintoihin
        liikeInteraktio = InputSystem.actions.FindAction("Move");
        sprintInteraktio = InputSystem.actions.FindAction("Sprint");
        ampumisInteraktio = InputSystem.actions.FindAction("Shoot");
        hyppyInteraktio = InputSystem.actions.FindAction("Jump");
        
        // Haetaan Animator-komponentti lapsiobjektista
        animator = GetComponentInChildren<Animator>();
    }

    void PaivitaSyotteidenTila(bool estetty)
    {
        if (syotteetEstetty == estetty)
            return;

        syotteetEstetty = estetty;

        if (estetty)
        {
            liikeInteraktio?.Disable();
            sprintInteraktio?.Disable();
            hyppyInteraktio?.Disable();
            wasdLiike = Vector2.zero;

            if (animator != null)
            {
                animator.SetFloat("Speed", 0);
            }
        }
        else
        {
            liikeInteraktio?.Enable();
            sprintInteraktio?.Enable();
            hyppyInteraktio?.Enable();
        }
    }

    void Update()
    {
        bool estetty = LiikkuminenEstetty;
        PaivitaSyotteidenTila(estetty);

        // Jos Einari on kuollut tai kaatunut jätin iskusta, lopetetaan koodin suoritus tähän
        if (estetty)
        {
            return;
        }
    
        // Luetaan pelaajan liikesyöte joka ruudunpäivityksellä
        wasdLiike = liikeInteraktio != null ? liikeInteraktio.ReadValue<Vector2>() : Vector2.zero;

        // Tarkistetaan, painettiinko ampumisnappia
        if (ampumisInteraktio != null && ampumisInteraktio.WasPressedThisFrame())
        {
            animator.SetTrigger("Shoot");
        }

        // Tarkistetaan, painettiinko hyppynappia JA onko hahmo maassa
        if (hyppyInteraktio != null && hyppyInteraktio.WasPressedThisFrame() && Mathf.Abs(einariFysiikka.linearVelocity.y) < 0.05f)
        {
            einariFysiikka.AddForce(Vector3.up * hyppyVoima, ForceMode.Impulse);
            animator.SetTrigger("Jump");

            // Soitetaan hyppyääni
            if (audioSource != null && hyppyAani != null)
            {
                audioSource.PlayOneShot(hyppyAani);
            }
        }

        // Päivitetään animaattorin "Speed"-parametri sen mukaan, liikkuuko hahmo eteen/taakse
        if (Mathf.Abs(wasdLiike.y) > 0.1f)
        {
            if (sprintInteraktio != null && sprintInteraktio.IsPressed())
            {
                animator.SetFloat("Speed", 10);
            }
            else
            {   
                animator.SetFloat("Speed", 5);
            }
        }
        else
        {   
            animator.SetFloat("Speed", 0);
        }
    }

    void FixedUpdate()
    {
        if (LiikkuminenEstetty)
        {
            if (einariFysiikka != null && !einariFysiikka.isKinematic)
            {
                einariFysiikka.linearVelocity = new Vector3(0f, einariFysiikka.linearVelocity.y, 0f);
            }
            return;
        }

        float nopeus = (sprintInteraktio != null && sprintInteraktio.IsPressed())
            ? juoksuNopeus
            : kavelyNopeus;

        Vector3 liike = transform.forward * wasdLiike.y * nopeus;

        einariFysiikka.linearVelocity = new Vector3(
            liike.x,
            einariFysiikka.linearVelocity.y,
            liike.z);

        transform.Rotate(0, wasdLiike.x * kaantoNopeus, 0);
    }

    void OnDisable()
    {
        // Palautetaan actionit varmuuden vuoksi, jos objekti poistuu käytöstä
        if (syotteetEstetty)
        {
            liikeInteraktio?.Enable();
            sprintInteraktio?.Enable();
            hyppyInteraktio?.Enable();
            syotteetEstetty = false;
        }
    }
}
