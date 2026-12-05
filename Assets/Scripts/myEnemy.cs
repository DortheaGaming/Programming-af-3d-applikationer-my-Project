using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class myEnemy : MonoBehaviour
{
    private enemyHealth Health;
    bool isWalking = false;
    private float walkSpeed; 

    float sphereRadius;
    private GameObject player;
    public LayerMask CCPlayer;

    void Start()
    { 
        Health = GetComponent<enemyHealth>();

        if (gameObject.tag == "levelOne")
        {
            sphereRadius = 9;
            walkSpeed = 2f;
        }
        else if (gameObject.tag == "levelTwo")
        {
            sphereRadius = 12;
            walkSpeed = 4f;
        }
        else if (gameObject.tag == "levelThree")
        {
            sphereRadius = 15;
            walkSpeed = 6f;
        }

        player = GameObject.FindGameObjectWithTag("Player");
    }
    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (gameObject.tag == "levelOne")
            {
                Health.SetEnemyHealth(-100);
            }
            else if (gameObject.tag == "levelTwo")
            {
                Health.SetEnemyHealth(-50);
            }
            else if (gameObject.tag == "levelThree")
            {
                Health.SetEnemyHealth(-25);
            }
        }
    }
    private void Update()
    {
        if (gameObject.activeSelf == true)
        {
            if (Physics.CheckSphere(transform.position, sphereRadius, CCPlayer))
            {
                isWalking = true; 
            }

            if (isWalking == true)
            {
                transform.position = Vector3.MoveTowards(
                                    transform.position,
                                    player.transform.position,
                                    walkSpeed * Time.deltaTime
                                            );
            }

            if (enemyHealth.EHealth == 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
