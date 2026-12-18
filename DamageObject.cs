using UnityEngine;

public class DamageObject : MonoBehaviour
{
    public int damageAmount = 20;


    private void OnTriggerEnter(Collider other)
    {


        PlayerHealth player = other.GetComponent<PlayerHealth>();


        if (player != null)
        {
            player.TakeDamage(damageAmount);
       
       
        }
   
   
    }
}
