using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ContractPageUI : MonoBehaviour
{
    private ContractUI contractUI;

    [SerializeField]
    private ContractSO contractSO;

    [SerializeField]
    private TextMeshProUGUI contractTitle;

    [SerializeField]
    private TextMeshProUGUI contractDesc;

    [SerializeField]
    private GameObject powerUI;

    [SerializeField]
    private TextMeshProUGUI powerText;

    [SerializeField]
    private GameObject presenceUI;

    [SerializeField]
    private TextMeshProUGUI presenceText;

    [SerializeField]
    private GameObject threatUI;

    [SerializeField]
    private TextMeshProUGUI threatText;

    [SerializeField]
    private Animator contractAnimator;

    public void SetupContract(ContractUI contractUI)
    {
        this.contractUI = contractUI;

        contractTitle.text = contractSO.contractName;
        contractDesc.text = contractSO.contractDesc;

        powerUI.SetActive(contractSO.powerAdjust != 0);
        presenceUI.SetActive(contractSO.presenceAdjust != 0);
        threatUI.SetActive(contractSO.threatAdjust != 0);

        string powerPre = "";

        if (contractSO.powerAdjust > 0)
        {
            powerPre = "+";
        }

        powerText.text = powerPre + contractSO.powerAdjust.ToString();

        string presencePre = "";

        if (contractSO.presenceAdjust > 0)
        {
            presencePre = "+";
        }

        presenceText.text = presencePre + contractSO.presenceAdjust.ToString() + "%";

        string threatPre = "";

        if (contractSO.threatAdjust > 0)
        {
            threatPre = "+";
        }

        threatText.text = threatPre + contractSO.threatAdjust.ToString() + "%";
    }

    public void SignContract()
    {
        contractAnimator.SetTrigger("sign");
    }

    public void BurnContract()
    {
        contractAnimator.SetTrigger("burn");
    }

    public void SummonContract()
    {
        contractAnimator.SetTrigger("summon");
    }

    public ContractSO GetContractSO()
    {
        return contractSO;
    }
}
