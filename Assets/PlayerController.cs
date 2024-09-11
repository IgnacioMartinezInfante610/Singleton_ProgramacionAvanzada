using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        // Buscar el GameManager en la escena
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        // Play shooting sound when the player clicks the left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            SoundManager.instance.PlaySound("shoot");
            gameManager.AddPoints(1); // Incrementa el contador de puntos en el GameManager
        }
    }
}
