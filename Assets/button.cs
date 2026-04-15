using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class button : MonoBehaviour
{
    public GUIStyle guistilim;
    
    

    
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnGUI()
    {
        if (GUI.Button(new Rect(25, 25, Screen.width, 25) , ("PLAY "), guistilim)) {
            SceneManager.LoadScene("game");
        }

            
        
        
    }
}

