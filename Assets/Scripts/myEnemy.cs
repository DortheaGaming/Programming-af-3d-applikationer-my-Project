using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class myEnemy : MonoBehaviour
{
    private enemyHealth Health;
    bool isWalking = false;
    private float walkSpeed;
    bool coreRunning = false;
    float attackSeconds;
    GameObject attackCollider; 


    float sphereRadius;
    private GameObject player;
    public LayerMask CCPlayer;

    [System.Obsolete]
    void Start()
    { 
        Health = GetComponent<enemyHealth>();
        attackCollider = transform.Find("attackCollider")?.gameObject;

        if (gameObject.tag == "levelOne")
        {
            sphereRadius = 9;
            walkSpeed = 2f;
            attackSeconds = 10;
        }
        else if (gameObject.tag == "levelTwo")
        {
            sphereRadius = 12;
            walkSpeed = 3f;
            attackSeconds = 6;
        }
        else if (gameObject.tag == "levelThree")
        {
            sphereRadius = 15;
            walkSpeed = 4f;
            attackSeconds = 2;
        }

        player = GameObject.FindGameObjectWithTag("Player");
    }
    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "playerAttack")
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

            if (coreRunning == false)
            {
                StartCoroutine(EnemyAttack());
            }

            if (enemyHealth.EHealth == 0)
            {
                Destroy(gameObject);
            }
        }
    }

    IEnumerator EnemyAttack()
    {
        coreRunning = true;

        while (isWalking == true)
        {
            yield return new WaitForSeconds(attackSeconds);

            attackCollider.SetActive(true);

            yield return new WaitForSeconds(0.1f);

            attackCollider.SetActive(false);
        }

        coreRunning = false;
    }
}
