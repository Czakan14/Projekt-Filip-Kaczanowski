using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class FinalCollectable : MonoBehaviour
{
    [Header("Ustawienia")]
    public float rotationSpeed = 100f;

    [Header("Audio")]
    public AudioClip pickupSound;
    public float volume = 1f;

    [Header("UI")]
    public TMP_Text endText;

    [Header("Menu")]
    public float delayBeforeMenu = 1f;

    private bool taken = false;
    private MeshRenderer[] renderers;

    void Start()
    {
        // Ukryj napis na starcie
        if (endText != null)
            endText.gameObject.SetActive(false);

        // Upewnij się, że collider jest triggerem
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;

        // Pobierz wszystkie renderery do ukrycia obiektu
        renderers = GetComponentsInChildren<MeshRenderer>();
    }

    void Update()
    {
        // Obrót collectible
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (taken) return;
        if (!other.CompareTag("Player")) return;

        taken = true;

        // Dźwięk
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);

        // Pokaż napis "The End"
        if (endText != null)
            endText.gameObject.SetActive(true);

        // Ukryj collectible zamiast niszczyć natychmiast
        if (renderers != null)
        {
            foreach (var r in renderers)
                r.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        // Uruchom coroutine ładowania menu
        StartCoroutine(LoadMenuDelayed());
    }

    private IEnumerator LoadMenuDelayed()
    {
        yield return new WaitForSecondsRealtime(delayBeforeMenu);
        SceneManager.LoadScene(0);
    }
}
