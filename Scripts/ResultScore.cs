using UnityEngine;
using TMPro;

public class ResultScore : MonoBehaviour
{
    int Finalscore = ScoreManager.score;
    [SerializeField] private TextMeshProUGUI ResultscoreText;
    // Start is called before the first frame update
    void Start()
    {
        ResultscoreText.text = "Your score: " + Finalscore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
