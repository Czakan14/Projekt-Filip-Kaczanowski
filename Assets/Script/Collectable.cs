using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public class Collectable : MonoBehaviour
{
    public static event Action OnCollected;
    public static int total;

    [Header("Ustawienia")]
    public float rotationSpeed = 100f;
    public GameObject doorToOpen;

    [Header("Info Panel (opcjonalne)")]
    public Sprite infoImage;   // ← TU WRZUCASZ JPG

    [Header("Audio")]
    public AudioClip pickupSound;
    public float volume = 1f;

    private bool isCollected = false;

    // Runtime UI
    private GameObject canvasGO;
    private GameObject panelGO;
    private bool panelOpen = false;

    void Awake()
    {
        total++;
        GetComponent<Collider>().isTrigger = true;
    }

    void Update()
    {
        // Obrót coina (działa też przy pauzie)
        transform.Rotate(0f, rotationSpeed * Time.unscaledDeltaTime, 0f, Space.World);

        // Zamknięcie panelu klawiszem E
        if (panelOpen && Input.GetKeyDown(KeyCode.E))
        {
            ClosePanel();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;

            // Otwórz drzwi
            if (doorToOpen != null)
                doorToOpen.SetActive(false);

            // Dźwięk
            if (pickupSound != null)
                AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);

            OnCollected?.Invoke();

            // Jeśli jest obrazek – pokaż panel
            if (infoImage != null)
            {
                ShowImagePanel();
            }
            else
            {
                // Jeśli nie ma obrazka – usuń coin od razu
                Destroy(gameObject);
            }
        }
    }

    // =========================
    // UI PANEL (TWORZONY W RUNTIME)
    // =========================

    void ShowImagePanel()
    {
        // Canvas
        canvasGO = new GameObject("InfoCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasGO.AddComponent<GraphicRaycaster>();

        // Panel fullscreen
        panelGO = new GameObject("Panel");
        panelGO.transform.SetParent(canvasGO.transform, false);

        Image panelImage = panelGO.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.75f);

        RectTransform panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // Image z JPG
        GameObject imgGO = new GameObject("InfoImage");
        imgGO.transform.SetParent(panelGO.transform, false);

        Image img = imgGO.AddComponent<Image>();
        img.sprite = infoImage;
        img.preserveAspect = true;

        RectTransform imgRT = imgGO.GetComponent<RectTransform>();
        imgRT.anchorMin = new Vector2(0.05f, 0.05f);
        imgRT.anchorMax = new Vector2(0.95f, 0.95f);
        imgRT.offsetMin = Vector2.zero;
        imgRT.offsetMax = Vector2.zero;

        // Pauza gry
        Time.timeScale = 0f;
        panelOpen = true;
    }

    void ClosePanel()
    {
        // Wznów grę
        Time.timeScale = 1f;
        panelOpen = false;

        // Usuń UI
        if (canvasGO != null)
            Destroy(canvasGO);

        // Usuń coin
        Destroy(gameObject);
    }
}
