using UnityEngine;
using System;

public class InputManager : MonoBehaviour
{
    public Action OnSqueezeStart;
    public Action OnSqueezeStop;

    private bool isSqueezing = false;


    void Start()
    {
        // Request focus for keyboard input
        TouchScreenKeyboard.Open("", TouchScreenKeyboardType.Default);
        Debug.Log("Requested keyboard focus");
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.Q)) // Q is held
        {
            if (!isSqueezing)
            {
                isSqueezing = true;
                OnSqueezeStart?.Invoke(); // Trigger only once when starting
            }
        }
        else // Q is not held
        {
            if (isSqueezing)
            {
                isSqueezing = false;
                OnSqueezeStop?.Invoke(); // Trigger only once when stopping
            }
        }
    }
}
