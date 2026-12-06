using UnityEngine;
using UnityEngine.InputSystem;

public class playerHealth : MonoBehaviour
{
    public static float Health;
    public float MaxHealth;

    [SerializeField]
    private HealthBarUI healthBar;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthBar.MaxHealth = MaxHealth;
        SetHealth(100f);
    }

    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            SetHealth(-10f);
        }
    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);

       healthBar.SetPlayerHealth(Health);

    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "attackOne")
        {
            SetHealth(-5);
        }
        else if (collision.gameObject.tag == "attackTwo")
        {
            SetHealth(-10);
        }
        else if (collision.gameObject.tag == "attackThree")
        {
            SetHealth(-15);
        }
    }
}
