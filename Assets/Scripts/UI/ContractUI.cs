using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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
    private Button signButton;

    [SerializeField]
    private Button burnButton;

    [SerializeField]
    private SFXObject papersSFX;

    [SerializeField]
    private SFXObject burnSFX;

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

        SetButtonInteractability(false);
    }

    void OnDisable()
    {
        ContractManager.OnToggleContractUI -= ToggleContractUI;
    }

    private void SetButtonInteractability(bool toggle)
    {
        signButton.interactable = toggle;
        burnButton.interactable = toggle;
    }

    private void TrySetActiveContract(int activeContractIndex)
    {
        if (activeContractIndex >= contractPages.Length)
        {
            contractsFinishedFader.ToggleFade(true);
            activeContractIndex = -1;
            contractManager.SetContractsFinished();
            SetButtonInteractability(false);
            return;
        }

        StartCoroutine(ButtonInteractDelay());

        contractPages[activeContractIndex].SummonContract();
    }

    private IEnumerator ButtonInteractDelay()
    {
        SetButtonInteractability(false);
        yield return new WaitForSeconds(2f);
        SetButtonInteractability(true);
    }

    public void CloseMenu()
    {
        if (!contractManager)
        {
            Debug.Log("No Contract Manager");
        }

        StopAllCoroutines();

        contractManager.CloseContracts();
    }

    public void EnactContract()
    {
        if (!contractManager)
        {
            Debug.Log("No Contract Manager");
        }

        ContractPageUI activePage = contractPages[activeContract];

        activePage.SignContract();

        contractManager.EnactContract(activePage.GetContractSO());

        activeContract++;
        TrySetActiveContract(activeContract);
    }

    public void BurnContract()
    {
        if (!contractManager)
        {
            Debug.Log("No Contract Manager");
        }

        ContractPageUI activePage = contractPages[activeContract];

        activePage.BurnContract();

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

        AudioManager.PlaySFX(papersSFX, Camera.main.transform.position);

        SetButtonInteractability(toggle);
    }
}
