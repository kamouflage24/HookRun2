using System.Collections.Generic;
using UnityEngine;

public class SafeHaven : MonoBehaviour
{
    private readonly HashSet<Collider> playerColliders = new HashSet<Collider>();
    private void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other) && playerColliders.Add(other) && playerColliders.Count == 1)
        {
            HavenManager manager = HavenManager.Instance;
            if(manager == null)
            {
                Debug.LogError("no HavenManager");
                return;
            }
            manager.EnterHaven(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (playerColliders.Remove(other) && playerColliders.Count == 0)
        {
            HavenManager manager = HavenManager.Instance;
            if(manager == null)
            {
                Debug.LogError("no HavenManager");
                return;
            }
            manager.ExitHaven(this);
        }
    }
    private static bool IsPlayer(Collider other)
    {
        Transform current = other.transform;
        while(current != null)
        {
            if(current.CompareTag("Player") || current.CompareTag("Boat"))
            {
                return true;
            }

            current = current.parent;
        }
        return false;
    }
    // Update is called once per frame

}
