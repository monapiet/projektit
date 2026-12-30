using System.Collections;
using UnityEngine;

public class JattilainenAI : MonoBehaviour
{
    public HaamunHeallth health;
    Transform pelaaja;
    Animator animator;

    [Header("Liikkuminen ja Hyökkäys")]
    [SerializeField] float liikkumisNopeus = 3.5f;
    [SerializeField] float hyokkaysEtaisyys = 4.5f;
    [SerializeField] float hyokkaysKesto = 1.6f;
    [SerializeField] int hyokkayksiaEnnenDizzya = 3; // Kuinka monen iskun jälkeen menee dizzyyn
    [SerializeField] float kaantymisNopeus = 10f;

    [Header("Kapulan vahinko pelaajalle")]
    [SerializeField] int kapulaVahinko = 1;
    [SerializeField] float iskuSade = 3.2f;
    [SerializeField] Transform iskuKeskiPiste; // Valinnainen: esim. kapulan kärki tai edessä oleva piste

    [Header("Pökerrystila (Dizzy)")]
    [SerializeField] float dizzyKesto = 3.5f; // Kuinka monta sekuntia jättiläinen on pökertyneenä

    public bool OnPokertynyt { get; private set; } = false;

    [Header("Äänet (valinnainen)")]
    [SerializeField] AudioClip hyokkaysAani;  // Miehen ääni
    [SerializeField] AudioClip tumahdusAani;  // Kapulan tumahdusääni
    AudioSource audioSource;

    [Header("Saapuminen")]
    public GameObject spawniSavuPrefab;
    public AudioClip spawniAani;

    bool hyokkaaNyt = false;
    bool vahinkoTehtyTassaIskussa = false;
    int hyokkaysLaskuri = 0;

    void Start()
    {
        if (spawniSavuPrefab != null)
        {
            Instantiate(spawniSavuPrefab, transform.position, Quaternion.identity);
        }

        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && spawniAani != null)
        {
            audio.PlayOneShot(spawniAani);
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            pelaaja = playerObj.transform;

        animator = GetComponent<Animator>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        health = GetComponent<HaamunHeallth>();
        if (health == null)
            health = GetComponentInParent<HaamunHeallth>();

        audioSource = GetComponent<AudioSource>();

        float maanKorkeus = HaeMaanKorkeus(transform.position);
        transform.position = new Vector3(transform.position.x, maanKorkeus, transform.position.z);
    }

    void Update()
    {
        if (pelaaja == null || health == null || health.dead || hyokkaaNyt || OnPokertynyt)
            return;

        EinarinHealth einariHealth = pelaaja.GetComponent<EinarinHealth>();
        if (einariHealth != null && einariHealth.dead)
        {
            if (animator != null) animator.SetBool("Kavelee", false);
            return;
        }

        KaannaKohtiPelaajaa();

        Vector3 kohdeVaaka = new Vector3(pelaaja.position.x, transform.position.y, pelaaja.position.z);
        float etaisyys = Vector3.Distance(transform.position, kohdeVaaka);

        if (etaisyys > hyokkaysEtaisyys)
        {
            Vector3 uusiPaikka = Vector3.MoveTowards(transform.position, kohdeVaaka, liikkumisNopeus * Time.deltaTime);
            uusiPaikka.y = HaeMaanKorkeus(uusiPaikka);
            transform.position = uusiPaikka;

            if (animator != null) animator.SetBool("Kavelee", true);
        }
        else
        {
            StartCoroutine(TeeHyppyIsku());
        }
    }

    void KaannaKohtiPelaajaa()
    {
        if (pelaaja == null) return;

        Vector3 suunta = new Vector3(
            pelaaja.position.x - transform.position.x,
            0f,
            pelaaja.position.z - transform.position.z
        );

        if (suunta.sqrMagnitude > 0.001f)
        {
            Quaternion tavoiteKierto = Quaternion.LookRotation(suunta);
            transform.rotation = Quaternion.Slerp(transform.rotation, tavoiteKierto, kaantymisNopeus * Time.deltaTime);
        }
    }

    float HaeMaanKorkeus(Vector3 paikka)
    {
        Vector3 aloitus = paikka + Vector3.up * 2.0f;
        RaycastHit[] osumat = Physics.RaycastAll(aloitus, Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore);

        float parasY = paikka.y;
        float lahinMatka = float.MaxValue;

        foreach (RaycastHit hit in osumat)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform) || hit.collider.CompareTag("Player"))
                continue;

            if (hit.distance < lahinMatka)
            {
                lahinMatka = hit.distance;
                parasY = hit.point.y;
            }
        }

        return parasY;
    }

    IEnumerator TeeHyppyIsku()
    {
        hyokkaaNyt = true;
        vahinkoTehtyTassaIskussa = false;

        if (animator != null)
        {
            animator.SetBool("Kavelee", false);
            animator.SetTrigger("Lyo");
        }

        KaannaKohtiPelaajaa();

        yield return new WaitForSeconds(hyokkaysKesto);

        if (health != null && health.dead)
        {
            hyokkaaNyt = false;
            yield break;
        }

        hyokkaysLaskuri++;

        if (hyokkaysLaskuri >= hyokkayksiaEnnenDizzya)
        {
            hyokkaysLaskuri = 0;
            OnPokertynyt = true;
            if (animator != null) animator.SetBool("Huilaa", true);

            yield return new WaitForSeconds(dizzyKesto);

            OnPokertynyt = false;
            if (animator != null) animator.SetBool("Huilaa", false);
        }

        hyokkaaNyt = false;
    }

    // Kutsutaan Animation Eventistä kun kapula osuu maahan
    public void TeeKapulaVahinko()
    {
        if (vahinkoTehtyTassaIskussa || OnPokertynyt || (health != null && health.dead))
            return;

        if (pelaaja == null)
            return;

        EinarinHealth einariHealth = pelaaja.GetComponent<EinarinHealth>();
        if (einariHealth == null || einariHealth.dead)
            return;

        Vector3 keskipiste = iskuKeskiPiste != null
            ? iskuKeskiPiste.position
            : transform.position + transform.forward * 2.0f;

        float etaisyysPelaajaan = Vector3.Distance(
            new Vector3(keskipiste.x, pelaaja.position.y, keskipiste.z),
            pelaaja.position
        );

        if (etaisyysPelaajaan <= iskuSade)
        {
            vahinkoTehtyTassaIskussa = true;
            einariHealth.TakeDamage(kapulaVahinko, true);
        }
    }

    // Kutsutaan Animation Eventistä hyökkäysanimaatiossa
    public void SoitaHyokkaysAani()
    {
        if (health != null && health.dead)
            return;

        if (audioSource != null && hyokkaysAani != null)
            audioSource.PlayOneShot(hyokkaysAani);
    }

    // Kutsutaan Animation Eventistä kun kapula osuu maahan
    public void SoitaTumahdusAani()
    {
        if (health != null && health.dead)
            return;

        if (audioSource != null && tumahdusAani != null)
            audioSource.PlayOneShot(tumahdusAani);
    }
}
