using System;
using UnityEngine;

public class ContractUI : MonoBehaviour
{
    private int activeContract = 0;
    private ContractManager contractManager;

    [SerializeField]
    private CanvasGroupFader uiFader;

    [SerializeField]
    private ContractPageUI[] contractPages;

    [SerializeField]
    private CanvasGroupFader contractsFinishedFader;

    [SerializeField]
    private AudioClip burnSFX;

    [SerializeField]
    private ParticleSystem burnFX;

    void Start()
    {
        ContractManager.OnToggleContractUI += ToggleContractUI;

        uiFader.SetCanvasGroupAlpha(0f);
        uiFader.ToggleBlockRaycasts(false);

        contractsFinishedFader.SetCanvasGroupAlpha(0f);

        foreach (ContractPageUI pageUI in contractPages)
        {
            pageUI.SetupContract(this);
        }

        TrySetActiveContract(activeContract);
    }

    void OnDisable()
    {
        ContractManager.OnToggleContractUI -= ToggleContractUI;
    }

    private void TrySetActiveContract(int activeContractIndex)
    {
        if (activeContractIndex >= contractPages.Length)
        {
            contractsFinishedFader.ToggleFade(true);
            activeContractIndex = -1;
            contractManager.SetContractsFinished();
            return;
        }

        contractPages[activeContractIndex].SummonContract();
    }

    public void CloseMenu()
    {
        if (!contractManager)
        {
            Debug.Log("No Contract Manager");
        }

        contractManager.CloseContracts();
    }

    public void EnactContract(ContractPageUI pageUI)
    {
        if (!contractManager)
        {
            Debug.Log("No Contract Manager");
        }

        contractManager.EnactContract(pageUI.GetContractSO());

        activeContract++;
        TrySetActiveContract(activeContract);
    }

    public void BurnContract()
    {
        if (!contractManager)
        {
            Debug.Log("No Contract Manager");
        }

        activeContract++;
        TrySetActiveContract(activeContract);

        burnFX.Play();
    }

    private void ToggleContractUI(object sender, bool toggle)
    {
        if (!contractManager)
        {
            contractManager = sender as ContractManager;
        }

        uiFader.ToggleFade(toggle);
        uiFader.ToggleBlockRaycasts(toggle);
    }
}
