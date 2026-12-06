using UnityEngine;
using UnityEngine.InputSystem;

public class enemyHealth : MonoBehaviour
{
    public float EHealth;
    public float enemyMaxHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetEnemyHealth(100f);
    }

    private void Update()
    {
        if (EHealth == 0)
        {
            Destroy(gameObject);
        }
    }
    public void SetEnemyHealth(float healthChange)
    {
        EHealth += healthChange;
        EHealth = Mathf.Clamp(EHealth, 0, enemyMaxHealth);

    }
}
