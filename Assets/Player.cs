using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Slider health;
    int current_hp = 100;
    private float time;
    public TextMesh hp;
    void Start()
    {
        time = 0;
    }

    // Update is called once per frame
    void Update()
    {

        time += Time.deltaTime;

        if(time > 3)
        {
            updateHealth();
            time = 0;
            
        }
    }

    void updateHealth()
    {
        health.value -= 5f;
        current_hp -= 10;
        //hp.text = " " + current_hp;
    }
}
