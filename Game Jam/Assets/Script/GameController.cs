using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{

    public GameObject gun;
    public GameObject crosshair;

    void Awake()
    {
        gun.SetActive(false);
        crosshair.SetActive(false);
   
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

}