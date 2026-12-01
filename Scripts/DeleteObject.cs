using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DeleteObject : MonoBehaviour
{
    float deleteTimer = 0.0f;
    [SerializeField]float lifeTime = 10.0f;  //生成する間隔（秒）
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Umbrella")
        {
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        deleteTimer += Time.deltaTime;        //時間の加算

        if (deleteTimer >= lifeTime)     //タイマーの時間が生成間隔を超えたら
        {
            Destroy(this.gameObject);
            deleteTimer = 0;                  //タイマーリセット
        }
    }
   /*  public void DeleteAllObjects()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag("Object");
        foreach (GameObject obj in objects)
        {
            Destroy(obj);
        }
    } */
}
