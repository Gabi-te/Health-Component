
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int MaxHealth = 100;
    public int currentHealth;

    public Healthbar Healthbar;


    void Start()
    {
        currentHealth = MaxHealth;
        Healthbar.SetMaxHealth(MaxHealth); // sets the health to max value when game starts



    }

    public void TakeDamage(int damage) // when player takes damage
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, MaxHealth); // minimum heath set to 0
        Healthbar.SetHealth(currentHealth);

    }
}
