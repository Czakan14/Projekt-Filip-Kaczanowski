using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;

    [SerializeField] private AudioClip musicClip; // Opcjonalnie: przypisz w Inspectorze

    private AudioSource audioSource;

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Pobierz AudioSource
            audioSource = GetComponent<AudioSource>();

            // Ustaw klip (jeśli nie przypisany w Inspectorze, weź z AudioSource)
            if (audioSource.clip == null && musicClip != null)
                audioSource.clip = musicClip;

            // Ustawienia odtwarzania
            audioSource.playOnAwake = true;
            audioSource.loop = true;

            // Odtwarzaj, jeśli nie gra
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}