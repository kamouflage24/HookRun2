
using UnityEngine;

public class HavenManager : MonoBehaviour
{
    public static HavenManager Instance;

    public bool IsInSafeHaven {get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void EnterHaven()
    {
        IsInSafeHaven = true;
        Debug.Log("Entered heaven - No threats, No fishs");
    }
    public void ExitHaven()
    {
        IsInSafeHaven = false;
        Debug.Log("Exited heaven - threats active, fishs here");
    }
}
