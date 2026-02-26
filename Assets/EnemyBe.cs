using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class EnemyBe : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Slider health;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            takeDamage();
        }
    }

    void takeDamage() {

        health.value -= 10f;

    }
}
