using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class code : MonoBehaviour
{
    Vector3 pozisyon1;
    public Transform baslangic1;
    public Transform bitis1;
    public float hiz1;
    // Start is called before the first frame update
    void Start()
    {
        pozisyon1 = baslangic1.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y == baslangic1.position.y)
        {
            pozisyon1 = bitis1.position;
        }
        if (transform.position.y == bitis1.position.y)
        {
            pozisyon1 = baslangic1.position;
        }

        transform.position = Vector3.MoveTowards(transform.position, pozisyon1, hiz1 * Time.deltaTime);
    }


}

