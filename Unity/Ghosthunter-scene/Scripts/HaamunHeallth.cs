using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HaamunHeallth : MonoBehaviour
{
    public Animator animator;
    public int health = 8;
    public bool dead = false;

    [Header("Äänet")]
    [SerializeField] AudioClip hurtSound;
    [SerializeField] AudioClip deathSound;
    [SerializeField] float kuolemaAaniVoimakkuus = 5f;
    [SerializeField] GameObject veriEfektiPrefab;
    [SerializeField] GameObject verilammikkoPrefab;

    [Header("Voittoäänet (Mission Complete)")]
    [SerializeField] AudioSource loppuvastusMusiikkiSource; // Vedä tähän loppuvastuksen musiikin AudioSource
    [SerializeField] AudioClip missionCompleteSound; // Oma äänitehoste, kun Mission Complete ilmestyy
    [SerializeField] float voittoAaniVoimakkuus = 1f;

    [Header("Vihollislaskuri ja Voitto")]
    [SerializeField] GameObject voittoCanvas; // Valinnainen: koko Canvas
    [SerializeField] GameObject missionCompletePanel; // Esim. MissionComplite Canvaksen alla
    [SerializeField] float viiveAlkuvalikkoon = 5f; // Kuinka kauan Mission Complete näkyy ennen StartMenuun siirtymistä
    [SerializeField] string alkuvalikkoSceneNimi = "StartMenu";

    static float kuolinAnimaatioViiveKoodissa = 3.5f;
    static int tavoiteMaara = 4;
    static int kukistetutViholliset = 0;
    static bool laskuriAlustettuScenessa = false;
    static bool voittoKaynnistetty = false;

    AudioSource audioSource;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (!laskuriAlustettuScenessa)
        {
            kukistetutViholliset = 0;
            voittoKaynnistetty = false;
            laskuriAlustettuScenessa = true;
        }

        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(false);
    }

    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded)
        {
            laskuriAlustettuScenessa = false;
        }
    }

    public void TakeDamage(int damage)
    {
        if (dead) return;

        // Tarkistetaan, onko tämä jättiläinen ja onko se dizzy-tilassa
        JattilainenAI jattilainenAI = GetComponentInParent<JattilainenAI>();
        if (jattilainenAI == null)
        {
            jattilainenAI = GetComponentInChildren<JattilainenAI>();
        }

        if (jattilainenAI != null && !jattilainenAI.OnPokertynyt)
        {
            return;
        }

        health -= damage;
        if (veriEfektiPrefab != null)
        {
            Instantiate(veriEfektiPrefab, transform.position + Vector3.up * 1.2f, Quaternion.identity);
        }

        if (health <= 0)
        {
            Debug.Log($"[HaamunHeallth] LAUKAISEE NoHealth-TRIGGERIN! health={health}, dead={dead}");
            dead = true;
            if (animator != null) animator.SetTrigger("NoHealth");

            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            Invoke(nameof(LuoVerilammikko), 1.5f);

            foreach (AudioSource s in GetComponents<AudioSource>())
            {
                s.Stop();
            }

            if (audioSource != null && deathSound != null)
            {
                audioSource.PlayOneShot(deathSound, kuolemaAaniVoimakkuus);
            }

            // Ilmoitetaan spawnerille, että haamu kuoli
            HaamuSpawner spawner = FindFirstObjectByType<HaamuSpawner>();
            if (spawner != null)
            {
                spawner.HaamuKuoli();
            }

            // Kasvatetaan vihollislaskuria ja tarkistetaan voitto
            kukistetutViholliset++;
            Debug.Log($"Kukistettuja vihollisia: {kukistetutViholliset}/{tavoiteMaara}");

            if (!voittoKaynnistetty && kukistetutViholliset >= tavoiteMaara)
            {
                voittoKaynnistetty = true;
                StartCoroutine(NaytaVoittoJaSiirryMainMenuun());
            }
        }
        else
        {
            if (animator != null) animator.SetTrigger("GetShot");

            if (hurtSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(hurtSound, 3.0f);
            }
        }
    }

    void PysaytaLoppuvastusMusiikkiJaSoitaTehoste()
    {
        // Sammutetaan erikseen annettu loppuvastusmusiikki
        if (loppuvastusMusiikkiSource != null)
        {
            loppuvastusMusiikkiSource.Stop();
        }

        // Varmistetaan myös, että jos scenessä on BackgroundMusic-objekti, sen musiikki sammuu
        GameObject bgMusicObj = GameObject.Find("BackgroundMusic");
        if (bgMusicObj != null)
        {
            foreach (AudioSource bgSource in bgMusicObj.GetComponents<AudioSource>())
            {
                bgSource.Stop();
            }
        }

        // Haetaan Inspectorin klipi tai ladataan se kansiosta Assets/Resources/Sounds/MissionCompleteSound
        AudioClip soitettavaKlippi = missionCompleteSound;
        if (soitettavaKlippi == null)
        {
            soitettavaKlippi = Resources.Load<AudioClip>("Sounds/MissionCompleteSound");
        }

        // Soitetaan oma Mission Complete -tehoste luotettavasti 2D-äänenä erillisellä AudioSourcella
        if (soitettavaKlippi != null)
        {
            GameObject aaniObj = new GameObject("MissionCompleteAudio");
            AudioSource voittoSource = aaniObj.AddComponent<AudioSource>();
            voittoSource.clip = soitettavaKlippi;
            voittoSource.spatialBlend = 0f; // 2D-ääni, kuuluu varmasti riippumatta kameran etäisyydestä
            voittoSource.volume = Mathf.Clamp01(voittoAaniVoimakkuus);
            voittoSource.Play();

            Destroy(aaniObj, soitettavaKlippi.length + 0.5f);
            Debug.Log($"[HaamunHeallth] Soitetaan Mission Complete -ääni: '{soitettavaKlippi.name}'");
        }
        else
        {
            Debug.LogWarning("[HaamunHeallth] Mission Complete -ääniklippiä ei löytynyt Inspectorista eikä polusta Resources/Sounds/MissionCompleteSound!");
        }
    }

    IEnumerator NaytaVoittoJaSiirryMainMenuun()
    {
        float animaatioAika = 0f;
        while (animaatioAika < kuolinAnimaatioViiveKoodissa)
        {
            animaatioAika += Time.unscaledDeltaTime;
            yield return null;
        }

        if (voittoCanvas == null)
        {
            Canvas c = FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
            if (c != null) voittoCanvas = c.gameObject;
        }

        if (missionCompletePanel == null && voittoCanvas != null)
        {
            Transform loytynyt = voittoCanvas.transform.Find("MissionComplite");
            if (loytynyt == null) loytynyt = voittoCanvas.transform.Find("MissionComplete");
            if (loytynyt != null) missionCompletePanel = loytynyt.gameObject;
        }

        // Näytetään Mission Complete, sammutetaan loppuvastusmusiikki ja soitetaan voittotehoste
        if (voittoCanvas != null)
            voittoCanvas.SetActive(true);

        if (missionCompletePanel != null)
            missionCompletePanel.SetActive(true);

        PysaytaLoppuvastusMusiikkiJaSoitaTehoste();

        float valikkoAika = 0f;
        while (valikkoAika < viiveAlkuvalikkoon)
        {
            valikkoAika += Time.unscaledDeltaTime;
            yield return null;
        }

        LataaMainMenu();
    }

    void LataaMainMenu()
    {
        Time.timeScale = 1f;
        laskuriAlustettuScenessa = false;
        voittoKaynnistetty = false;

        string kohdeScene = string.IsNullOrWhiteSpace(alkuvalikkoSceneNimi) ? "StartMenu" : alkuvalikkoSceneNimi;
        Debug.Log($"[HaamunHeallth] Ladataan scene: '{kohdeScene}'");

        if (Application.CanStreamedLevelBeLoaded(kohdeScene))
        {
            SceneManager.LoadScene(kohdeScene);
        }
        else
        {
            Debug.LogError($"[HaamunHeallth] Scenea '{kohdeScene}' ei voi ladata! Lisää '{kohdeScene}' Build Profiles / Build Settings -listaan.");
        }
    }

    void LuoVerilammikko()
    {
        if (verilammikkoPrefab != null)
        {
            Vector3 lammikkoPaikka = new Vector3(transform.position.x, transform.position.y + 0.03f, transform.position.z);
            Instantiate(verilammikkoPrefab, lammikkoPaikka, Quaternion.identity);
        }
    }
}
