using System;
using UnityEngine;

public class ContractManager : MonoBehaviour
{
    private bool contractsFinished = false;

    [SerializeField]
    private EnvironmentInteractable contractInteract;

    public static EventHandler<bool> OnToggleContractUI;

    void Start()
    {
        contractInteract.OnEnvironmentInteracted += OpenContracts;
        contractsFinished = false;
    }

    void OnDisable()
    {
        contractInteract.OnEnvironmentInteracted -= OpenContracts;
    }

    private void OpenContracts()
    {
        PlayerInteractor.Instance.SetInteractorBusy(true);
        OnToggleContractUI?.Invoke(this, true);
    }

    public void CloseContracts()
    {
        PlayerInteractor.Instance.DelayInteractorUnbusy();
        OnToggleContractUI?.Invoke(this, false);
    }

    public void SetContractsFinished()
    {
        contractsFinished = true;
    }

    public void EnactContract(ContractSO contract)
    {
        AttributeManager.Instance.UpdatePowerValue(contract.powerAdjust);
        AttributeManager.Instance.UpdatePresenceValue(contract.presenceAdjust);
        AttributeManager.Instance.UpdateThreatValue(contract.threatAdjust);

        if (contract.soulContract)
        {
            //Permanently record soul mark taken
            SaveManager.Instance.IncrementSoulCompromised();
        }
    }

    public bool AreContractsFinished()
    {
        return contractsFinished;
    }
}
