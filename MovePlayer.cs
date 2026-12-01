using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    SphereCollider sphereCol;
    public float rotation_speed = 100f; //�v���C���[�̉�]���x
    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        float rotation = Input.GetAxis("Horizontal") * rotation_speed * Time.deltaTime; //AorD�L�[�ŉ�]
        transform.Rotate(0, rotation, 0);
    }
}
