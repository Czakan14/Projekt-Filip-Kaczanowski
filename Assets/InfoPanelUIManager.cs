using UnityEngine;
using UnityEngine.UI;

public class InfoPanelUIManager : MonoBehaviour
{
    public static InfoPanelUIManager Instance;

    [Header("UI")]
    public GameObject panel;   // fullscreen panel
    public Image image;        // Image component (JPG)

    private bool isOpen = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        panel.SetActive(false);
    }

    void Update()
    {
        if (!isOpen) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Close();
        }
    }

    public void ShowImage(Sprite sprite)
    {
        image.sprite = sprite;
        panel.SetActive(true);
        isOpen = true;

        // ⏸️ PAUZA GRY
        Time.timeScale = 0f;
    }

    void Close()
    {
        panel.SetActive(false);
        isOpen = false;

        // ▶️ WZNÓW GRĘ
        Time.timeScale = 1f;
    }
}
