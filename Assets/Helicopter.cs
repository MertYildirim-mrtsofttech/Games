using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Helicopter : MonoBehaviour
{
    Rigidbody yercekimi;
    public int guc;
    
    // Start is called before the first frame update
    void Start()
    {
        yercekimi = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {
        //float yatay = Input.GetAxisRaw("Horizontal");
        //float dikey = Input.GetAxisRaw("Vertical");

        

        //Vector3 vec = new Vector3(yatay, 0, dikey);
       
        //yercekimi.AddForce(vec*guc);
        

        if (Input.GetKey(KeyCode.K))
        {
            //GetComponent<Rigidbody>().velocity = transform.up * 75 * Time.deltaTime;
            transform.Translate(0, +1 * Time.deltaTime, 0);

        }
        else if (Input.GetKey(KeyCode.E))
            {
            //GetComponent<Rigidbody>().velocity = transform.forward  * 100 * Time.deltaTime;
            transform.Translate(0, -1 * Time.deltaTime, 0);
        }





    }
}
