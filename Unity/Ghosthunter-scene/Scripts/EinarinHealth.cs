using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EinarinHealth : MonoBehaviour
{
    public Animator animator;
    public GameObject gameOverImage;
    public int health = 20;
    public Slider healthBar;
    public GameObject healthbar;
    public bool dead = false;
    public bool kaatunut = false;

    private bool gameOverKaynnistetty = false;
    private Coroutine kaatuminenCoroutine;
    private Rigidbody rb;

    [Header("Äänet")]
    [SerializeField] AudioClip punchSound;
    [SerializeField] AudioClip hurtSound;
    [SerializeField] AudioClip deathSound;
    [SerializeField] AudioClip gameOverSound;
    [SerializeField] AudioSource backgroundMusic;
    AudioSource hahmonAudioSource;
    [SerializeField] AudioClip jattiHurtSound;
    [SerializeField] AudioSource gameOverAudioSource;

    [Header("Kaatuminen (Jätti)")]
    [SerializeField] float kaatumisenKesto = 1.2f;

    [Header("Valikkoon siirtyminen")]
    [SerializeField] int startMenuBuildIndex = 0;
    [SerializeField] float menuViiveKuolemanJalkeen = 3f;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();

        AudioSource[] sources = GetComponents<AudioSource>();
        hahmonAudioSource = sources.Length > 1 ? sources[1] : GetComponent<AudioSource>();

        if (gameOverImage != null)
        {
            gameOverImage.SetActive(false);
        }

        if (healthBar != null)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = health;
            healthBar.value = health;
        }
    }

    void FixedUpdate()
    {
        // Estää liukumisen fysiikalla, kun Einari on kuollut tai kaatunut jätin iskusta
        if ((dead || kaatunut) && rb != null && !rb.isKinematic)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
#else
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
#endif
        }
    }

    public void TakeDamage(int damage, bool jatinIsku = false)
    {
        Debug.Log("TakeDamage kutsuttu! damage: " + damage + ", jatinIsku: " + jatinIsku + ", kaatunut: " + kaatunut);
        if (dead) return;
        health -= damage;

        if (punchSound != null && hahmonAudioSource != null)
        {
            hahmonAudioSource.pitch = 1f;
            hahmonAudioSource.clip = punchSound;
            hahmonAudioSource.time = 0.25f;
            hahmonAudioSource.Play();
        }

        if (health <= 0)
        {
            health = 0;
            dead = true;
            kaatunut = false;
            animator.SetTrigger("Dead");

            if (deathSound != null && hahmonAudioSource != null)
            {
                hahmonAudioSource.pitch = 1f;
                hahmonAudioSource.PlayOneShot(deathSound);
            }
        }
        else
        {
            if (jatinIsku)
            {
                if (kaatuminenCoroutine != null)
                {
                    StopCoroutine(kaatuminenCoroutine);
                }
                kaatuminenCoroutine = StartCoroutine(KaaduHetkeksi(kaatumisenKesto));
            }

            StartCoroutine(ReagoiOsumaanViiveella(0.35f, jatinIsku));
        }

        if (healthBar != null)
        {
            healthBar.value = health;
        }
    }

    IEnumerator KaaduHetkeksi(float kesto)
    {
        kaatunut = true;
        yield return new WaitForSeconds(kesto);
        kaatunut = false;
        kaatuminenCoroutine = null;
    }

    // Voidaan kutsua myös jatti-hurt-animaation lopussa Animation Eventillä
    public void LopetaKaatuminen()
    {
        kaatunut = false;
        if (kaatuminenCoroutine != null)
        {
            StopCoroutine(kaatuminenCoroutine);
            kaatuminenCoroutine = null;
        }
    }

    IEnumerator ReagoiOsumaanViiveella(float viive, bool jatinIsku)
    {
        yield return new WaitForSeconds(viive);

        if (!dead)
        {
            if (jatinIsku)
            {
                animator.SetTrigger("JattiHit");
            }
            else
            {
                animator.SetTrigger("Hit");
            }

            AudioClip soitettavaAani = jatinIsku && jattiHurtSound != null ? jattiHurtSound : hurtSound;
            if (soitettavaAani != null && hahmonAudioSource != null)
            {
                hahmonAudioSource.PlayOneShot(soitettavaAani);
            }
        }
    }

    public void SoitaHurtAani()
    {
    }

    public void GameOver()
    {
        if (gameOverKaynnistetty) return;
        gameOverKaynnistetty = true;

        Debug.Log("GameOver kutsuttu objektilla: " + gameObject.name);

        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        AudioSource gameOverSoittaja = gameOverAudioSource != null ? gameOverAudioSource : hahmonAudioSource;
        HiljennaMuutAanet(gameOverSoittaja);

        if (gameOverImage != null)
        {
            gameOverImage.SetActive(true);
        }

        if (healthbar != null)
        {
            healthbar.SetActive(false);
        }

        StartCoroutine(SoitaGameOverJaPysayta());
    }

    void HiljennaMuutAanet(AudioSource suojattuLahde)
    {
        AudioSource[] kaikkiLahteet = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

        foreach (AudioSource lahde in kaikkiLahteet)
        {
            if (lahde == null || lahde == suojattuLahde)
                continue;

            lahde.Stop();
            lahde.mute = true;
        }
    }

    IEnumerator SoitaGameOverJaPysayta()
    {
        AudioSource soittaja = gameOverAudioSource != null ? gameOverAudioSource : hahmonAudioSource;
        float aanenKesto = 0.1f;

        if (gameOverSound != null && soittaja != null)
        {
            soittaja.mute = false;
            soittaja.volume = 1f;
            soittaja.pitch = 1f;
            soittaja.loop = false;
            soittaja.PlayOneShot(gameOverSound, 1f);
            aanenKesto = Mathf.Max(0.1f, gameOverSound.length);
            Debug.Log("Soitetaan GameOver-ääni: " + gameOverSound.name + " (" + aanenKesto + "s) lähteellä: " + soittaja.name);
        }
        else
        {
            Debug.LogWarning("GameOver-ääni jäi soimatta. gameOverSound: " + (gameOverSound != null) + ", soittaja: " + (soittaja != null));
        }

        float kokonaisOdotus = aanenKesto + menuViiveKuolemanJalkeen;
        Debug.Log("Odotetaan reaaliajassa: " + kokonaisOdotus + "s");
        yield return new WaitForSecondsRealtime(kokonaisOdotus);

        Time.timeScale = 1f;
        SceneManager.LoadScene(startMenuBuildIndex);
    }
}
