using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunOffset : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    [SerializeField]
    private Vector3 targetOffset;

    [SerializeField]
    private float movespeed;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        MoveGun();
    }

    void MoveGun()
    {
        transform.position = Vector3.Lerp(transform.position, target.position + targetOffset, movespeed * Time.deltaTime);
    }

}
