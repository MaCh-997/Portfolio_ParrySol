using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using UnityEngine;

public class MainManager : MonoBehaviour
{    
    [SerializeField] private GameObject Title; // UIキャンバスの参照
    [SerializeField] private GameObject GameOver; // UIキャンバスの参照
    [SerializeField] private GameObject Timer; // UIキャンバスの参照
    //[SerializeField] private GameObject Score; // スコアマネージャーの参照
    [SerializeField] private GameObject Player; // プレイヤーの参照
    [SerializeField] private GameObject Floor; // 床の参照
    [SerializeField] private GameObject Object; // objectの参照
    [SerializeField] private SpawnObject SpawnObject; // スポーンマネージャーの参照
    [SerializeField] private ChangeUmbrellaColor ChangeUmbrellaColor; // スポーンマネージャーの参照
    [SerializeField] private TimerManager TimerManager; // タイマーマネージャーの参照

    void Update()
    {
        if (Title != null && Title.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space)) // スペースキーが押されたら
            {
                StartGame(); // ゲーム開始
            }
        }
    }
    public void StartGame()
    {
        Title.SetActive(false); // タイトル画面を非表示
        GameOver.SetActive(false); // ゲームオーバー画面を非表示
        Timer.SetActive(true); // タイマーを有効化
        //Score.SetActive(true); // スコアマネージャーを有効化
        Player.SetActive(true); // プレイヤーを有効化
        Floor.SetActive(true); // 床を有効化
        Object.SetActive(true); // objectを有効化
        TimerManager.gameObject.SetActive(true); // タイマーマネージャーを有効化
        if(SpawnObject != null)
        {
            //SpawnObject.StartSpawning(); // スポーンマネージャーを有効化
            //ChangeUmbrellaColor.ResetUmbrella(); // ChangeUmbrellaColorのResetUmbrellaメソッドを呼び出す
            TimerManager.Start(); // TimerのStartメソッドを呼び出す
        }
    }
}
