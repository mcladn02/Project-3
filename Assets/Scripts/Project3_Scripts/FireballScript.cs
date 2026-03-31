using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FireballScript : MonoBehaviour
{
    public int playerHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = 2;
        print(playerHealth);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Fire")
        {
            playerHealth--;
            print(playerHealth);
            if (playerHealth <= 0)
            {
               SceneManager.LoadScene("Loss Screen");
            }
        }
    }
}
