using UnityEngine;
using UnityEngine.InputSystem;

public class enemyHealth : MonoBehaviour
{
    public static float EHealth;
    public float enemyMaxHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetEnemyHealth(100f);
    }

    public void SetEnemyHealth(float healthChange)
    {
        EHealth += healthChange;
        EHealth = Mathf.Clamp(EHealth, 0, enemyMaxHealth);

    }
}
