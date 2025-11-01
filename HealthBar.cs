using System.Xml.Schema;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private RectTransform bar;
    public PlayerController playerController;  // Drag Player here in Inspector
    private Image barImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bar = GetComponent<RectTransform>();
        barImage = GetComponent<Image>();
        if (Health.totalHealth <= 0.3f)
        {
            barImage.color = Color.red;
        }
        SetSize(Health.totalHealth);
    }



public void Damage(float damage)
    {
        if((Health.totalHealth -= damage) >= 0f)
        {
            Health.totalHealth -= damage;
        }
        else
        {
            Health.totalHealth = 0f;

        }

        if(Health.totalHealth < 0.3f)
        {
            barImage.color = Color.red;
        }

        SetSize(Health.totalHealth);
    }


    public void SetSize(float size)
    {
        bar.localScale = new Vector3(size, 1f);
    }

        public void ResetHealth()
{
    Health.totalHealth = 1f;  
    barImage.color = Color.green;
    SetSize(1f);  
    Debug.Log("Health reset to 100%!");
}


}   

