using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform firepoint;
    public GameObject bulletprefab;



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            shoot();
        }
    }

    void shoot()
    {
        Instantiate(bulletprefab, firepoint.position, firepoint.rotation);
    }


}
