using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectMoving : MonoBehaviour
{
    [SerializeField] private float parryDuration = 2.0f;    
    public float speed = 1.0f;                              
    public float parryspeed = 5.0f;                         
    private bool isParryWindow = false;                     
    private float parryTimer = 0f;
    private Rigidbody rb;
    private Vector3 moveDirection = Vector3.forward;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();                 
    }

    public void SetDirection(Vector3 dir)
    {
        moveDirection = dir.normalized;     
    }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.W))                
        {
            OpenUmbrella();                             
        }

        
        if (isParryWindow)
        {
            parryTimer += Time.deltaTime;
            if (parryTimer > parryDuration)             
            {
                isParryWindow = false;
            }
        }
    }

    void OpenUmbrella()
    {
        
        isParryWindow = true;
        parryTimer = 0f;                                
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.velocity = moveDirection * speed;
    }

    void OnCollisionEnter(Collision collision)
    {   
        Debug.Log("何かに当たりました: " + collision.gameObject.name);
        if (collision.gameObject.tag == "Umbrella")
        {    
            Debug.Log("Umbrella Hit");                    
            if (isParryWindow)
            {
                moveDirection = -moveDirection;
                speed = parryspeed;

                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.AddScore(100);
                } //追加しました
                
                Debug.Log("Parry Successed");
            }
            else
            {
                Debug.Log("Parry Failed");
            }        
        }
        
        if(collision.gameObject.tag == "Wall" || collision.gameObject.tag == "Player")  
        {    
            Destroy(gameObject);    
        }

    }
}
