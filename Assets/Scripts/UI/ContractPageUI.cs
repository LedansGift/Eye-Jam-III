using UnityEngine;
using UnityEngine.UI;

public class ContractPageUI : MonoBehaviour
{
    private ContractUI contractUI;

    [SerializeField]
    private ContractSO contractSO;

    [SerializeField]
    private Animator contractAnimator;

    [SerializeField]
    private Button signButton;

    [SerializeField]
    private Button burnButton;

    private void SetButtonInteractability(bool toggle)
    {
        signButton.interactable = toggle;
        burnButton.interactable = toggle;
    }

    public void SetupContract(ContractUI contractUI)
    {
        this.contractUI = contractUI;

        SetButtonInteractability(false);
    }

    public void SignContract()
    {
        SetButtonInteractability(false);

        contractAnimator.SetTrigger("sign");
        contractUI.EnactContract(this);
    }

    public void BurnContract()
    {
        SetButtonInteractability(false);

        contractAnimator.SetTrigger("burn");
        contractUI.BurnContract();
    }

    public void SummonContract()
    {
        SetButtonInteractability(true);

        contractAnimator.SetTrigger("summon");
    }

    public ContractSO GetContractSO()
    {
        return contractSO;
    }
}
