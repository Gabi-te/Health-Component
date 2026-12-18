using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
   public Slider slider; // gets slider from unity

   public void SetMaxHealth(int Health)
    {
        slider.maxValue = Health; // sets health max value 
        slider.value = Health;


    }



   public void SetHealth(int Health)
    {
        slider.value = Health; // sets the value of the health from unity
    }
}
