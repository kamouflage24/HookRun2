using System.Collections.Generic;
using UnityEngine;

public class HavenManager : MonoBehaviour
{
    public static HavenManager Instance;

    private readonly HashSet<SafeHaven> activeHavens = new HashSet<SafeHaven>();

    public bool IsInSafeHaven {get {return activeHavens.Count > 0;} }

    private void Awake()
    {
        Instance = this;
    }

    public void EnterHaven(SafeHaven haven)
    {
        if(haven != null && activeHavens.Add(haven) && activeHavens.Count == 1)
        {
            Debug.Log("Entered heaven - No threats, No fishs");
        }
        
    }
    public void ExitHaven(SafeHaven haven)
    {
        if(haven != null && activeHavens.Remove(haven) && activeHavens.Count == 0)
        {
            Debug.Log("Exited heaven - threats active, fishs here");
        }
        
    }
}
