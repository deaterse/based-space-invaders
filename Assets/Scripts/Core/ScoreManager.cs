using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private int _score;
    public int Score
    {
        get => _score;
        private set
        {
            if(value >= 0)
            {
                _score = value;
            }
            UpdateUI();
        }
    }

    [SerializeField] private TMP_Text _scoreText;

    private void Start()
    {
        Score = 0;
    }

    private void UpdateUI()
    {
        _scoreText.text = $"SCORE: {_score}";
    }

    public void AddScore(int value)
    {
        Score += value;
    }
}
