using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    void Update()
    {
        // Play shooting sound when the player clicks the left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            SoundManager.instance.PlaySound("shoot");
        }
    }
}
