using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Font : MonoBehaviour
{
    private TextMesh tm;

    
    void Start()
    {
        tm = GetComponent<TextMesh>();
        tm.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKey)
            tm.text = tm.text + Input.inputString;
    }
}
