using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class TimerManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText; // タイマー表示用のTextコンポーネント
    [SerializeField] public float time; // タイマーの開始時間（秒）
    private float initialTime; // 初期時間を保存
    //[SerializeField] private ChangeUmbrellaColor ChangeUmbrellaColor; // ChangeUmbrellaColorの参照
    public static TimerManager instance; // シングルトンインスタンス
    public bool isRunning = false; // タイマーが動作中かどうかのフラグ

    public void Awake()
    {
        if (instance == null)
        {
            instance = this; // シングルトンインスタンスを設定
            initialTime = time; // 初期時間を保存
        }
    }
    // Start is called before the first frame update
    public void Start()
    {
        time = initialTime; // タイマーを初期時間にリセット
        isRunning = true; // タイマーを動作開始
        timerText.text = "Time: " + time.ToString("F1"); // タイマー表示を更新
    }

    // Update is called once per frame
    void Update()
    {
        if (0 <= time && isRunning) 
        {
            time -= Time.deltaTime;
            timerText.text = "Time: " + time.ToString("F1");
        }
        else if(time < 0 && isRunning)
        {
            //ChangeUmbrellaColor.Restart();  
            SceneManager.LoadScene("ResultScene");
            return;
        }
        else if (time < 0 && !isRunning)
        {
            timerText.text = "Time: 0.0";
        }
    }

    public void StopTimer()
    {        
        isRunning = false; // タイマーを停止
        Debug.Log("Timer stopped at: " + time.ToString("F1") + " seconds");
    }
}
