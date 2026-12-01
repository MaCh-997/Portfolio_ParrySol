using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public static int score = 0;

    [SerializeField] private TextMeshProUGUI scoreText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        score = 0;
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score now: " + score);
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score : " + score.ToString();
        }
    }

    /* public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    } */

    /* public void ResultScore()
    {
        if(scoreText != null)
        {// 結果画面にスコアを渡す処理をここに追加
        // 例: PlayerPrefs.SetInt("FinalScore", score);
            scoreText.text = "Your Score : " + score.ToString();
        }

    } */
}
