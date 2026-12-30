using System.Collections;
using UnityEngine;
using TMPro;

public class HaamuSpawner : MonoBehaviour
{
    [Header("Vihollisten Prefabit")]
    public GameObject haamuPrefab;
    public GameObject bossPrefab; // Liitetään jättiläinen tähän myöhemmin

    [Header("Spawn-pisteet ja viive")]
    public Transform[] spawnPisteet;
    public Transform bossSpawnPiste;
    public float viiveEnnenUutta = 2.0f;

    [Header("Perushaamun spawni-efekti ja ääni")]
    public GameObject spawniEfektiPrefab; // Valmis efekti spawnattaville perushaamuille
    public Vector3 spawniEfektiOffset = new Vector3(0f, 0.5f, 0f);
    public float efektiViiveEnnenSpawnia = 1.0f; // Kuinka kauan efekti näkyy ennen kuin haamu ilmestyy
    public float spawniEfektiKesto = 4.0f;
    public AudioClip spawniAani; // Tehosteääni spawnaushetkeen
    public float spawniAaniVoimakkuus = 3f;

    [Header("Musiikki")]
    public AudioSource taustamusiikkiLahde; // Pelin taustamusiikin AudioSource
    public AudioClip bossMusiikki;          // Loppuvastuksen musiikkitiedosto
    public AudioClip voittoMusiikki;        // Valinnainen voittofanfaari bossin jälkeen

    [Header("UI-teksti (Valinnainen)")]
    public TextMeshProUGUI tilanneTeksti;

    [Header("Jättiläisen vinkki (UI)")]
    public TextMeshProUGUI jattiVinkkiTeksti;
    public string jattiVinkkiViesti = "Shoot only when the giant is dozing!";
    public float vinkkiKesto = 5f;

    private int elossaOlevat = 0;
    private bool kaksiHaamuaSpawnattu = false;
    private bool bossSpawnattu = false;
    private Coroutine vinkkiAjastin;

    void Start()
    {
        if (jattiVinkkiTeksti != null)
        {
            jattiVinkkiTeksti.gameObject.SetActive(false);
        }

        HaamunHeallth[] aloitusHaamut = FindObjectsByType<HaamunHeallth>(FindObjectsSortMode.None);
        elossaOlevat = 0;
        foreach (HaamunHeallth h in aloitusHaamut)
        {
            if (h.health > 0)
            {
                elossaOlevat++;
            }
        }

        PaivitaTeksti("Kukista haamu!");
    }

    public void HaamuKuoli()
    {
        elossaOlevat--;
        if (elossaOlevat < 0) elossaOlevat = 0;

        if (elossaOlevat == 0)
        {
            if (!kaksiHaamuaSpawnattu)
            {
                // 1. Eka haamu kuoli -> spawnataan tasan kerran 2 haamua
                kaksiHaamuaSpawnattu = true;
                StartCoroutine(SpawnaaKaksiHaamua());
            }
            else if (!bossSpawnattu && bossPrefab != null)
            {
                // 2. Molemmat 2 haamua kuolivat -> aloitetaan bossimusa ja spawnataan jättiläinen
                bossSpawnattu = true;
                StartCoroutine(SpawnaaBoss());
            }
            else
            {
                // 3. Kaikki viholliset (myös bossi) kukistettu!
                PaivitaTeksti("Kaikki viholliset kukistettu!");
                PiilotaJattiVinkki();
                if (voittoMusiikki != null)
                {
                    VaihdaMusiikki(voittoMusiikki, false);
                }
            }
        }
    }

    IEnumerator SpawnaaKaksiHaamua()
    {
        yield return new WaitForSeconds(viiveEnnenUutta);

        if (haamuPrefab == null || spawnPisteet.Length == 0) yield break;

        PaivitaTeksti("Kukista 2 haamua!");

        SoitaSpawniAani();

        Transform[] valitutPisteet = new Transform[2];
        for (int i = 0; i < 2; i++)
        {
            valitutPisteet[i] = spawnPisteet[i % spawnPisteet.Length];

            if (spawniEfektiPrefab != null)
            {
                GameObject efekti = Instantiate(
                    spawniEfektiPrefab,
                    valitutPisteet[i].position + spawniEfektiOffset,
                    valitutPisteet[i].rotation
                );
                Destroy(efekti, spawniEfektiKesto);
            }
        }

        if (efektiViiveEnnenSpawnia > 0f)
        {
            yield return new WaitForSeconds(efektiViiveEnnenSpawnia);
        }

        for (int i = 0; i < 2; i++)
        {
            Instantiate(haamuPrefab, valitutPisteet[i].position, valitutPisteet[i].rotation);
            elossaOlevat++;
        }
    }

    void SoitaSpawniAani()
    {
        if (spawniAani == null) return;

        GameObject aaniObj = new GameObject("HaamuSpawniAudio");
        AudioSource source = aaniObj.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        source.PlayOneShot(spawniAani, spawniAaniVoimakkuus);

        Destroy(aaniObj, spawniAani.length + 0.5f);
    }

    IEnumerator SpawnaaBoss()
    {
        // Pysäytetään vanha taustamusiikki heti kun haamut kuolevat (luo jännitystä viiveen ajaksi!)
        if (taustamusiikkiLahde != null && bossMusiikki != null)
        {
            taustamusiikkiLahde.Stop();
        }

        yield return new WaitForSeconds(viiveEnnenUutta);

        // Käynnistetään loppuvastusmusiikki loopilla
        VaihdaMusiikki(bossMusiikki, true);

        PaivitaTeksti("Loppuvastus saapuu!");
        Transform piste = bossSpawnPiste != null ? bossSpawnPiste : spawnPisteet[0];
        Instantiate(bossPrefab, piste.position, piste.rotation);
        NaytaJattiVinkki();
        elossaOlevat = 1;
    }

    private void NaytaJattiVinkki()
    {
        if (jattiVinkkiTeksti == null) return;

        jattiVinkkiTeksti.text = jattiVinkkiViesti;
        jattiVinkkiTeksti.gameObject.SetActive(true);

        if (vinkkiAjastin != null)
        {
            StopCoroutine(vinkkiAjastin);
        }

        if (vinkkiKesto > 0f)
        {
            vinkkiAjastin = StartCoroutine(PiilotaJattiVinkkiViiveella());
        }
    }

    private IEnumerator PiilotaJattiVinkkiViiveella()
    {
        yield return new WaitForSeconds(vinkkiKesto);
        PiilotaJattiVinkki();
    }

    private void PiilotaJattiVinkki()
    {
        if (vinkkiAjastin != null)
        {
            StopCoroutine(vinkkiAjastin);
            vinkkiAjastin = null;
        }

        if (jattiVinkkiTeksti != null)
        {
            jattiVinkkiTeksti.gameObject.SetActive(false);
        }
    }

    void VaihdaMusiikki(AudioClip uusiKappale, bool looppaa)
    {
        if (taustamusiikkiLahde == null || uusiKappale == null) return;

        taustamusiikkiLahde.Stop();
        taustamusiikkiLahde.clip = uusiKappale;
        taustamusiikkiLahde.loop = looppaa;
        taustamusiikkiLahde.Play();
    }

    void PaivitaTeksti(string viesti)
    {
        if (tilanneTeksti != null)
        {
            tilanneTeksti.text = viesti;
        }
    }
}
