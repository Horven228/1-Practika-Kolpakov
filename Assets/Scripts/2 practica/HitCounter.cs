using UnityEngine;
using TMPro;

public class HitCounter : MonoBehaviour
{
    public static HitCounter Instance { get; private set; }
    private int _hits = 0;

    [SerializeField] private TMPro.TMP_Text _scoreText; // Ссылка на текстовый компонент UI

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Сохраняем объект между сценами (опционально)
        }
        else
        {
            Destroy(gameObject);
        }

        // Инициализация текста, если компонент назначен
        if (_scoreText != null)
        {
            _scoreText.text = $"Hits: {_hits}";
        }
    }

    public void RegisterHit()
    {
        _hits++;
        Debug.Log($"Попадание! Общий счет: {_hits}");

        // Обновление текста на UI
        if (_scoreText != null)
        {
            _scoreText.text = $"Hits: {_hits}";
        }
    }
}