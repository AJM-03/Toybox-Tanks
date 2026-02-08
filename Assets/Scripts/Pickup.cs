using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    public bool landed = false;
    public GameObject destroyParticles;


    private void OnCollisionEnter(Collision col)
    {
        if (landed && !col.gameObject.CompareTag("Bullet"))
        {
            if (col.gameObject.CompareTag("Player"))  // Player Tank
            {
                col.gameObject.GetComponent<PlayerTank>().maxActiveBullets++;
            }
            else if (col.gameObject.CompareTag("Tank"))  // Enemy Tank
            {
                col.gameObject.GetComponent<AITank>().fireWaitTime /= 1.5f;
            }

            destroyParticles.SetActive(true);
            Destroy(gameObject);
        }
    }
}
