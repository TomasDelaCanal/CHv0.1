using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveText : MonoBehaviour
{
    public GameObject Grappleboi;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
      
            Grappleboi.SetActive(false);



        }

    }
}
