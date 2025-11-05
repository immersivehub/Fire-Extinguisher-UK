using UnityEngine;
using System;

public class MovePlayer : MonoBehaviour
{
    public Transform target; // Assign the target position & rotation in inspector

    // Action that triggers teleportation
    public static Action OnTeleport;

    private void OnEnable()
    {
        // Subscribe method to the action
        OnTeleport += TeleportToTarget;
    }

    private void OnDisable()
    {
        // Unsubscribe to avoid memory leaks
        OnTeleport -= TeleportToTarget;
    }

    public void TeleportToTarget()
    {
        if (target == null) return;

        // Move player to target position
        transform.position = target.position;

        // Rotate player to target rotation
        transform.rotation = target.rotation;

        Debug.Log("Player teleported!");
    }
}
