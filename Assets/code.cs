using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Code : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Playerr playerr = new Playerr();
        Bullett bullet = new Bullett();

        if (bullet.fired)
        {
            if (playerr.got_hit)
            {
                playerr.HP = playerr.HP - bullet.damage;
            }
        }

        Debug.Log("HP = " + playerr.HP);
    }
}

class Playerr
{
    public int HP = 100;
    public bool got_hit = true;
}

class Bullett
{
    public int damage = 20;
    public bool fired = true;
}
