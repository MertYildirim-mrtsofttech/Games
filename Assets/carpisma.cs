using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class carpisma : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject patlama;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision obj)
    {
        Debug.Log("OnCollisionEnter Carpisma gerceklesti");
        Destroy(this.gameObject);
        Instantiate(patlama, this.gameObject.transform.position, this.gameObject.transform.rotation);
    }
}
