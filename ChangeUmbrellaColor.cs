using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeUmbrellaColor : MonoBehaviour
{
    public SkinnedMeshRenderer[] skinnedMeshRenderers;
    [SerializeField] float alpha = 0.0f;
    int currentElementIndex = 0; //次に透明にする面
    int maxElements = 0; //透明にする傘の面の数
    [SerializeField]float parrytime = 5.0f;
    public AudioClip sound1;
    public AudioClip sound2;
    public AudioClip sound3;
    public GameObject effectPrefab;
    AudioSource audioSource;
    public bool isParry;

    // Start is called before the first frame update
    void Start()
    {
        skinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
        maxElements = 0;
        currentElementIndex = 0;
        isParry = true;
        foreach (var r in skinnedMeshRenderers)
        {
            if (r == null) continue;
            var count = r.sharedMaterials != null ? r.sharedMaterials.Length : 0;
            if (count > maxElements) maxElements = count;
        }
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if(parrytime >= 0.0f)
        {
           parrytime -= Time.unscaledDeltaTime;         
        }
        else
        {
            Time.timeScale = 1.0f; 
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).y > 0.5f && isParry)
        {
            if(collision.gameObject.CompareTag("Car"))
            {
                isParry = false; 
                Time.timeScale = 0.1f;
                audioSource.PlayOneShot(sound3);
                Instantiate(effectPrefab, transform.position, Quaternion.identity);
                ScoreManager.Instance.AddScore(300); 
                parrytime = 1.0f;
            }
            else
            {
                isParry = false; 
                Time.timeScale = 0.1f;
                audioSource.PlayOneShot(sound2);
                Instantiate(effectPrefab, transform.position, Quaternion.identity);
                ScoreManager.Instance.AddScore(200); 
                parrytime = 0.5f;  
            }
        }
        else if (collision.gameObject.CompareTag("Object") || collision.gameObject.CompareTag("Car"))
        {
            // Make only one element (material index) transparent per collision
            if (currentElementIndex >= maxElements-1) //return; // all elements already processed
            {
                GoToResultScene();
                return;
            }

            audioSource.PlayOneShot(sound1);
            Color newColor = new Color(1f, 1f, 1f, alpha);  

            // Find the renderer that contains the material at currentElementIndex and modify that material only
            foreach (var renderer in skinnedMeshRenderers)
            {
                if (renderer == null) continue;
                var sharedCount = renderer.sharedMaterials != null ? renderer.sharedMaterials.Length : 0;
                if (sharedCount <= currentElementIndex) continue;

                var mats = renderer.materials; // returns a copy we can modify
                var mat = mats[currentElementIndex];
                if (mat != null)
                {
                    mat.color = newColor;
                    mats[currentElementIndex] = mat;
                    renderer.materials = mats;
                    currentElementIndex++; // next collision will target next element
                    ScoreManager.Instance.AddScore(100);
                }
                break;
            }
        }
    }

    void GoToResultScene()
    {
        SceneManager.LoadScene("ResultScene");
    }
}
