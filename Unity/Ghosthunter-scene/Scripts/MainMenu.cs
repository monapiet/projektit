using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip clickSound;
    private bool isStarting = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        if (isStarting) return;
        isStarting = true;
        StartCoroutine(StartGameWithSound());
    }

    IEnumerator StartGameWithSound()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }

        if (sfxSource != null && clickSound != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }

        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        if (sfxSource != null && clickSound != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }
        Application.Quit();
    }
}
