using UnityEngine;
using TMPro;

public class ShipGameMode : MonoBehaviour
{
    public PlayerShip player;
    public TextMeshProUGUI healthdisplay;
    public bool gameOver = false;
    public TextMeshProUGUI gameOverDisplay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        healthdisplay.text = "Health:" + player.health;
        gameOverDisplay.gameObject.SetActive(gameOver);
    }
}
