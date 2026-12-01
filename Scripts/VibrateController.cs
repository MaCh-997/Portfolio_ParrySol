using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VibrateController : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f;   //振動の継続時間
    [SerializeField] private float frequency = 0.5f;  //振動の周波数
    [SerializeField] private float amplitude = 0.5f;  //振動の強さ
    [SerializeField] private float parryamplitude = 0.5f;  //振動の強さ
    private float parrytime = 5.0f;
    public ChangeUmbrellaColor changeUmbrellaColor;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter(Collision collision)
    {
        if(OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).y > 0.5f)
        {
            if(collision.gameObject.CompareTag("Object") || collision.gameObject.CompareTag("Car"))
            {
                CallVibrateControllerCoroutine(duration, frequency, parryamplitude);
            }
        }
        else if(collision.gameObject.CompareTag("Object") || collision.gameObject.CompareTag("Car"))
        {
            CallVibrateControllerCoroutine(duration, frequency, amplitude);
        }
    }

    void CallVibrateControllerCoroutine(float duration, float frequency, float amplitude)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, OVRInput.Controller.RTouch);
        StartCoroutine(StopVibrationAfterDuration(duration));
    }

    IEnumerator StopVibrationAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, OVRInput.Controller.RTouch);
    }
}
