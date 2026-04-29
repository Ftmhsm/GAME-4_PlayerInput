using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : Move
{
    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        currentinput = input.normalized;

        Debug.Log("Input: " + input);
    }
}
