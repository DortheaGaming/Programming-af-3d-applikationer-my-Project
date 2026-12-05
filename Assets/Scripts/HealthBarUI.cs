using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    public float Health, MaxHealth, Width, Height;

    [SerializeField]
    private RectTransform healthbar;


    public void SetMaxStress(float maxHealth)
    {
        MaxHealth = maxHealth;
    }

    public void SetPlayerHealth(float health)
    {
        Health = health;
        float newWidth = (Health / MaxHealth) * Width;

        healthbar.sizeDelta = new Vector2(newWidth, Height);
        //healthbar.transform.localScale = new Vector3(health / MaxHealth, 1, 1);
    }
}
