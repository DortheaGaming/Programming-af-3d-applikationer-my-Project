using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealthController : MonoBehaviour
{
    private playerHealth PH;
    public GameObject deathScreen;
    public Button pressYes;
    public Button pressNo;
    private GameObject player;

    void Update()
    {
        if (playerHealth.Health == 0f)
        {
            playerDeath();
        }
    }

    void playerDeath()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        PH = player.GetComponent<playerHealth>();
        PH.SetHealth(100);

        if (deathScreen.activeSelf == true)
        {
            return;
        }
        else
        {
            deathScreen.SetActive(true);
            Destroy(player);
        }
    }

    public void Yes()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
        Debug.Log("Yes was pressed");
    }

    public void No()
    {
        Application.Quit();
        Debug.Log("No was pressed");
    }
}
