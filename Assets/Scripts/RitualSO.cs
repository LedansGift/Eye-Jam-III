using System;
using UnityEngine;

public enum RitualType
{
    timing,
    precision,
    abundance
}

[Serializable]
[CreateAssetMenu(fileName = "Ritual", menuName = "Blood Ritual", order = 0)]
public class RitualSO : ScriptableObject
{
    public string ritualName;

    [TextArea]
    public string ritualDescription;

    [Range(0, 100)]
    public int bloodCost;

    [Range(-100, 100)]
    public int powerAdjust;

    [Range(-50, 50)]
    public int presenceAdjust;

    [Range(-50, 50)]
    public int threatAdjust;

    public RitualType ritualType;
    public bool apocalypticRitual;
}
