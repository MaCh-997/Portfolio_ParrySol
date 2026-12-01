using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Oculus.Interaction.Samples;
using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    [SerializeField]private GameObject[] ObjectPrefabs;
    [SerializeField]private GameObject Player;
    Vector3 playerPos = new Vector3(0, 0, 0);
    Vector3 spawnDir = new Vector3(0, 0, 0);
    GameObject player;
    private bool isGameStarted = false;
    private float timer = 0.0f;
    //private float size = 0.0f;
    [SerializeField]float spawnInterval = 2.0f;  //生成する間隔（秒）
    [SerializeField]float finalSpawnInterval = 1.0f;
    [SerializeField]float minRange = 5.0f; //最小生成距離
    [SerializeField]float maxRange = 15.0f; //最大生成距離
    private float angle = 0.0f; //生成角度
    public float radian = 0.0f;
    //private float upangle = 0.0f; //生成の上方向の角度
    [SerializeField] float throwForce = 500.0f; //飛ばす力の大きさ
    public TimerManager timerManager;
    
    // Start is called before the first frame update
    void Start()
    {
       isGameStarted = true;
       player = Player; 
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameStarted) return; // ゲームが開始されていない場合は何もしない

        timer += Time.deltaTime;        //時間の加算
        if(timerManager.time <= 60)
        {
            if(timer >= finalSpawnInterval)
            {
                SpawnEnemy();
                timer = 0;
            }
        }
        if (timer >= spawnInterval)     //タイマーの時間が生成間隔を超えたら
        {
            SpawnEnemy();               //関数呼び出し
            timer = 0;                  //タイマーリセット
        } 
    }
    public void SpawnEnemy()
    {
        //オブジェクトの生成
        playerPos = player.transform.position;  // 最新のプレイヤー位置を取得
        Debug.Log($"PP: {playerPos}");
        float spawnDis = Random.Range(minRange, maxRange);
        angle = Random.Range(0, 360);           //ランダムで角度を生成
        radian = 2*Mathf.PI*angle/360;    //角度をラジアンに変換

        // プレイヤーを中心とした球領域上に生成
        Vector3 spawnPosition = playerPos + new Vector3(spawnDis*Mathf.Cos(radian), 1, spawnDis*Mathf.Sin(radian)); //（水平ver）

        int randomIndex = Random.Range(0, ObjectPrefabs.Length);
        
        GameObject enemy = Instantiate(
            ObjectPrefabs[randomIndex], 
            spawnPosition, 
            Quaternion.identity);
        
        spawnDir = (playerPos - enemy.transform.position).normalized;
        enemy.GetComponent<Rigidbody>().AddForce(spawnDir * throwForce);   //力を加えて飛ばす if(changeUmbrellaColor.isParry == true)    
    }
}
