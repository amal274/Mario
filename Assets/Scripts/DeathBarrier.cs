using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBarrier : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) //if mario falls 
        {
            other.gameObject.SetActive(false); //disable the player
            GameManager.Instance.ResetLevel(3f);
        }
        else //if another object falls
        {
            Destroy(other.gameObject);
        }
    }
}
