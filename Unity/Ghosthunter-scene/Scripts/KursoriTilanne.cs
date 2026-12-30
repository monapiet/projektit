using UnityEngine;



public class KursoriTilanne : MonoBehaviour
{
    public enum KursoriTila
    {
        NaytaKursori,
        PiilotaJaLukitse
    }

    [SerializeField] private KursoriTila tilaAlussa = KursoriTila.NaytaKursori;

    private void Start()
    {
        AsetaTila(tilaAlussa);
    }

    public void AsetaTila(KursoriTila uusiTila)
    {
        if (uusiTila == KursoriTila.PiilotaJaLukitse)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
