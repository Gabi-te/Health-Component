using UnityEngine;

public class DamageObject : MonoBehaviour
{
    public int damageAmount = 20; // sets damage amount


    private void OnTriggerEnter(Collider other)
    {


        PlayerHealth player = other.GetComponent<PlayerHealth>(); 


        if (player != null)
        {
            player.TakeDamage(damageAmount); // applys the damage to the health 
       
       
        }
   
   
    }
}
