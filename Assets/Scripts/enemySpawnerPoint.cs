using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class enemySpawnerPoint : myEnemy
{
    public GameObject spawnPlatform;
    public Material inactive;
    public Material active;
    public Material finishedM;

    bool isFighting = false;
    bool finished = false;

    private GameObject player;
    private playerHealth PH;

    [SerializeField]
    List<myEnemy> myEnemies = new List<myEnemy>();

    void OnTriggerEnter(Collider collision)
    {
        if (isFighting == true || finished == true) { return; }

        if (collision.gameObject.tag == "Player")
        {
            isFighting = true;
            foreach (myEnemy enemy in myEnemies)
            {
                enemy.gameObject.SetActive(true);
                spawnPlatform.GetComponent<Renderer>().material = active;
            }
        }
    }

    private void Update()
    {
        if (isFighting == true)
        {
            myEnemies.RemoveAll(enemy => enemy == null);

            if (myEnemies.Count == 0)
            {
                spawnPlatform.GetComponent<Renderer>().material = finishedM;
                finished = true;
                isFighting = false;

                player = GameObject.FindGameObjectWithTag("Player");
                PH = player.GetComponent<playerHealth>();
                PH.SetHealth(100);
            }
        }
    }
}

