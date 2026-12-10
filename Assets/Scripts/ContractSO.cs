using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Contract", menuName = "Contract", order = 0)]
public class ContractSO : ScriptableObject
{
    public string contractName;

    [TextArea]
    public string contractDesc;

    [Range(-100, 100)]
    public int powerAdjust;

    [Range(-50, 50)]
    public int presenceAdjust;

    [Range(-50, 50)]
    public int threatAdjust;

    public bool soulContract;
}
