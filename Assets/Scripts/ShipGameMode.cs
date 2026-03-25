using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShipGameMode : MonoBehaviour
{
    public PlayerShip player;
    public TextMeshProUGUI healthdisplay;
    public bool gameOver = false;
    public TextMeshProUGUI gameOverDisplay;
    public Slider healthSlider;
    public int itemsCollected = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthSlider.minValue = 0f;
        healthSlider.maxValue = 100f;
        healthSlider.value = player.health;
    }

    // Update is called once per frame
    void Update()
    {
        healthdisplay.text = "Health:" + player.health;
        healthSlider.value = player.health;
        gameOverDisplay.gameObject.SetActive(gameOver);
    }
}
