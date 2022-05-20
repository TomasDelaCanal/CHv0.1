using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateWeapons : MonoBehaviour
{
    public GameObject gun;
    public GameObject crosshair;
    public GameObject Grappleboi;


    void Start()
    {
        
    }

  

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            gun.SetActive(true);
            crosshair.SetActive(true);
            Grappleboi.SetActive(true);



        } 
            
    }

}
