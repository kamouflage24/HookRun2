using UnityEngine;

public class SafeHaven : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HavenManager.Instance.EnterHaven();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HavenManager.Instance.ExitHaven();
        }
    }
    // Update is called once per frame

}
