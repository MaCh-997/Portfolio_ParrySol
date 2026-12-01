using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ControllBlenderShape : MonoBehaviour
{
    public SkinnedMeshRenderer skinnedMeshRenderer;
    private int m_Index;
    private float openLevel = 0f;
    [SerializeField] private float openSpeed = 10.0f;  
    [SerializeField] private float closeSpeed = 2.0f;  
    BoxCollider boxCol;
    Vector3 boxSize;
    public ChangeUmbrellaColor changeUmbrellaColor;

    void OnEnable()
    {
        Debug.Log("ControllBlenderShape OnEnable() called"); // デバッグ用
        openLevel = 0f; // openLevelを初期化
        if(skinnedMeshRenderer == null)
        {
            Debug.LogError("SkinnedMeshRenderer is not attached on: " + gameObject.name);
            return;
        }
        
        Debug.Log("SkinnedMeshRenderer found on: " + gameObject.name + ", Enabled: " + skinnedMeshRenderer.enabled);
       
        m_Index = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("キー 1");
        Debug.Log("BlendShape index for 'キー 1': " + m_Index);
        
        // 利用可能なすべての BlendShape 名をログに出力
        for (int i = 0; i < skinnedMeshRenderer.sharedMesh.blendShapeCount; i++)
        {
            Debug.Log("BlendShape " + i + ": " + skinnedMeshRenderer.sharedMesh.GetBlendShapeName(i));
        }
        
        if(m_Index == -1)
        {
            Debug.LogWarning("BlendShape name is not located!");
        }

        boxCol = GetComponent<BoxCollider>();
        if(boxCol == null)
        {
            Debug.LogError("BoxCollider is not attached!");
        }
        else
        {
            Debug.Log("BoxCollider found and enabled: " + boxCol.enabled);
            boxSize = boxCol.size;
            boxCol.enabled = true; // リスタート時に当たり判定を有効化
        }
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            //Debug.Log("W key pressed on: " + gameObject.name);
            if (skinnedMeshRenderer == null)
            {
                Debug.LogError("skinnedMeshRenderer is null!");
                return;
            }
            if (skinnedMeshRenderer.GetBlendShapeWeight(m_Index) == 0)      
            {
                /* skinnedMeshRenderer.SetBlendShapeWeight(m_Index, 100);      
                boxCol.enabled = false; */
                openLevel = 100f; // openLevelを最大に設定
                //Debug.Log("openlevel: " + openLevel);
            }                               
            else
            {
                /* skinnedMeshRenderer.SetBlendShapeWeight(m_Index, 0);        
                boxCol.enabled = true; */  
                openLevel = 0f; // openLevelを最小に設定 
                //Debug.Log("openlevel: " + openLevel);                             
            }
        }

        if(OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).y > 0.5f)   
        {
            openLevel -= openSpeed * Time.deltaTime;
            openLevel = Mathf.Clamp(openLevel, 0f, 100f);
        }
        else if(OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).y < -0.5f) 
        {
            openLevel += closeSpeed * Time.deltaTime;
            openLevel = Mathf.Clamp(openLevel, 0f, 100f);
        } 
        skinnedMeshRenderer.SetBlendShapeWeight(m_Index, openLevel);
        boxCol.size = boxSize * (1 - (openLevel / 100f)); 
        if(openLevel >= 50)
        {
           changeUmbrellaColor.isParry = true; 
        }
        if(openLevel == 0)
        {
           changeUmbrellaColor.isParry = false;
           Debug.Log("isParry = false");
        }
    }
}  

