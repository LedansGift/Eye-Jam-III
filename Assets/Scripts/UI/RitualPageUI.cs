using UnityEngine;

public class RitualPageUI : MonoBehaviour
{
    [SerializeField]
    private RitualSO ritual;

    public void CheckAvailableStatus() { }

    public RitualSO GetRitual()
    {
        return ritual;
    }

    public bool GetRitualAvailability()
    {
        return true;
    }

    public void SetRitualAccomplished()
    {
        //ritual had been done and is now greyed out
    }
}
