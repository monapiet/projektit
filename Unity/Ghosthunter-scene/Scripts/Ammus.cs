using UnityEngine;

public class Ammus : MonoBehaviour
{
    // Ammuksen aiheuttama vahinko
    public int damage = 1;
    // Ammuksen nopeus
    public float speed = 20f;
    // Estää osuman käsittelyn useammin kuin kerran
    private bool osunut = false;

    void Awake()
    {
        // Tulostaa ammuksen yksilöllisen tunnisteen debuggausta varten
        Debug.Log("AMMUS: " + GetInstanceID());
    }

    void Start()
    {
        // Asettaa ammuksen liikkeelle sen etusuunnan mukaan
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (osunut)
            return;

        // Ei käsitellä osumia pelaajaan
        if (other.CompareTag("Player"))
            return;

        // Tulostaa osuman kohteen nimen konsoliin
        Debug.Log("OSUI: " + other.name);

        // Jatketaan vain, jos osuttiin haamuun
        if (!other.CompareTag("Haamu"))
            return;

        // Haetaan HaamunHeallth suoraan osuman saaneesta haamusta (tai sen ylätasolta)
        HaamunHeallth haamu = other.GetComponentInParent<HaamunHeallth>();
        if (haamu == null || haamu.dead)
            return;

        // Jos kohteella on JattilainenAI, vahinkoa otetaan vain pökerryksessä (dizzy)
        JattilainenAI jattilainen = other.GetComponentInParent<JattilainenAI>();
        if (jattilainen != null && !jattilainen.OnPokertynyt)
        {
            osunut = true;
            Debug.Log("JÄTTI EI OLE DIZZY - EI VAHINKOA");
            Destroy(gameObject);
            return;
        }

        // Merkitään osuma käsitellyksi heti ennen vahinkoa
        osunut = true;

        Debug.Log("VAHINKO");
        haamu.TakeDamage(damage);
        Debug.Log("Haamun elämä: " + haamu.health);

        Destroy(gameObject);
    }
}
