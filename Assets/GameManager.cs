using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int playerPoints = 0;
    public int pointsToWin = 10;

    void Update()
    {
        // Check if the player has won
        if (playerPoints >= pointsToWin)
        {
            // Play victory sound and maybe load a new scene
            SoundManager.instance.PlaySound("explosion");
            Debug.Log("Level Complete!");
        }
    }

    // Method to add points to the player
    public void AddPoints(int points)
    {
        playerPoints += points;
    }
}
