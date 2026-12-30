using UnityEngine;

public class HaamunLiikutin : MonoBehaviour
{
    public HaamunHeallth health;
    [SerializeField]
    Transform pelaaja;
    [SerializeField] AudioClip alertSound;
    [SerializeField] AudioClip attackStartSound;

    AudioSource audioSource; // Kertaluontoiset äänet (alert, attackStart)
    AudioSource idleSound;   // Jatkuva idle-luuppi

    // Hyökkäys- ja havaintoetäisyydet sekä ajastimet
    [SerializeField]
    float attackRange = 10f;
    float attackCooldown = 3f;
    float attackTimer;
    Animator animator;
    bool odottaa = false;
    bool alertKaynnissa = false;
    bool pelaajaHuomattu = false;
    bool pelaajaAlueella = false;

    // Partioinnin ja liikkumisen säädöt
    [SerializeField]
    float liikkumisNopeus = 3f;
    [SerializeField]
    float liikkumisAika = 5f;

    [SerializeField]
    float odotusAika = 3f;

    float liikeLaskuri;
    float odotusLaskuri;

    void Start()
    {
        pelaaja = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
        health = GetComponent<HaamunHeallth>();

        AudioSource[] sources = GetComponents<AudioSource>();
        audioSource = sources[0];
        idleSound = sources[1];

        if (!idleSound.isPlaying)
        {
            idleSound.loop = true;
            idleSound.Play();
        }
    }

    void Update()
    {
        // Pysäytetään haamu, jos joko pelaaja tai haamu itse on kuollut
        if (pelaaja.GetComponent<EinarinHealth>().dead)
        {
            animator.SetFloat("Speed", 0);
            if (idleSound.isPlaying)
            {
                idleSound.Stop();
            }
            return;
        }

        if (health.dead)
        {
            return;
        }

        attackTimer += Time.deltaTime;
        float etaisyys = Vector3.Distance(
            transform.position,
            pelaaja.position);

        // --- TILA 1: Pelaaja on havaintoetäisyydellä -> Jahtaa ja hyökkää ---
        if (etaisyys > attackRange)
        {
            pelaajaAlueella = false;
        }

        if (etaisyys <= attackRange)
        {
            if (!pelaajaAlueella)
            {
                pelaajaAlueella = true;

                // Käynnistetään alert VAIN jos pelaaja huomataan kauempaa (yli 4.5m päästä)
                if (etaisyys > 4.5f)
                {
                    alertKaynnissa = true;
                    animator.SetTrigger("Alert");
                    Invoke(nameof(LopetaAlert), 1f);
                }
            }

            if (alertKaynnissa)
            {
                // Jos pelaaja ryntää lähelle kesken havahtumisen, keskeytetään alert heti!
                if (etaisyys <= 4.5f)
                {
                    CancelInvoke(nameof(LopetaAlert));
                    alertKaynnissa = false;
                    audioSource.Stop();
                    animator.ResetTrigger("Alert");
                    animator.Play("Idle"); // Vaihda tilalle oma liikkumis-/idle-tilasi nimi Animatorista, jos eri kuin "Idle"
                }
                else
                {
                    animator.SetFloat("Speed", 0);
                    return;
                }
            }

            Vector3 kohde = pelaaja.position;
            kohde.y = transform.position.y;

            transform.LookAt(kohde);

            if (etaisyys > 1.8f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    pelaaja.position,
                    liikkumisNopeus * Time.deltaTime);

                animator.SetFloat("Speed", 5);
            }
            else
            {
                animator.SetFloat("Speed", 0);

                if (attackTimer >= attackCooldown)
                {
                    Debug.Log("HYÖKKÄÄ");
                    animator.SetTrigger("AttackTrigger");
                    attackTimer = 0f;
                }
            }

            return;
        }

        // --- TILA 2: Pelaaja on kaukana -> Partioidaan vuorotellen liikkuen ja odottaen ---
        if (!odottaa)
        {
            liikeLaskuri += Time.deltaTime;

            animator.SetFloat("Speed", 5);

            transform.Translate(
                Vector3.forward *
                liikkumisNopeus *
                Time.deltaTime);

            if (liikeLaskuri >= liikkumisAika)
            {
                odottaa = true;
                liikeLaskuri = 0;
            }
        }
        else
        {
            odotusLaskuri += Time.deltaTime;

            animator.SetFloat("Speed", 0);

            if (odotusLaskuri >= odotusAika)
            {
                odottaa = false;
                odotusLaskuri = 0;
            }
        }
    }

    // Kutsutaan hyökkäysanimaation Animation Eventistä varsinaisella osumahetkellä
    public void TeeVahinkoa()
    {
        if (pelaaja.GetComponent<EinarinHealth>().dead)
            return;

        Debug.Log("TEEVAHINKOA KUTSUTTIIN");

        float etaisyys = Vector3.Distance(
            transform.position,
            pelaaja.position);

        // Vahinko (ja Einarin hoitama punch + hurt -ääni) tapahtuu vain kantaman sisällä
        if (etaisyys <= 2.2f)
        {
            pelaaja.GetComponent<EinarinHealth>().TakeDamage(1);

            Debug.Log("Einar HP: " +
                pelaaja.GetComponent<EinarinHealth>().health);
        }
    }

    void LopetaAlert()
    {
        alertKaynnissa = false;
    }

    // Kutsutaan Alert-animaation Animation Eventistä
    public void SoitaAlertAani()
    {
        if (alertSound != null)
        {
            audioSource.clip = alertSound;
            audioSource.Play();
        }
    }

    // Kutsutaan hyökkäysanimaation Animation Eventistä heti animaation alussa
    public void SoitaHyokkaysAlkuAani()
    {
        if (attackStartSound != null)
        {
            audioSource.PlayOneShot(attackStartSound);
        }
    }
}
