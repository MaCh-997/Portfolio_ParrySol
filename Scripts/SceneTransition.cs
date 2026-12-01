using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class SceneTransition : MonoBehaviour
{
    //int initialscore = ScoreManager.score;
    public void GoToMainScene()
    {
        SceneManager.LoadScene("MainScene"); 
    }
    public void GoToTitleScene()
    {
        SceneManager.LoadScene("TitleScene"); 
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) || OVRInput.Get(OVRInput.Button.One))
        {
            GoToMainScene();
        }
        else if(Input.GetKeyDown(KeyCode.Escape) || OVRInput.Get(OVRInput.Button.Two))
        {
            GoToTitleScene();
        }
    }
}
