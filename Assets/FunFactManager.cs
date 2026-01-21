using UnityEngine;
using TMPro;

public class FunFactUIManager : MonoBehaviour
{
    public static FunFactUIManager Instance;

    [Header("UI")]
    public GameObject panel;
    public TextMeshProUGUI funFactText;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void ShowFunFact(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        funFactText.text = text;
        panel.SetActive(true);
        Time.timeScale = 0f; // pauza gry
    }

    public void Close()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}
