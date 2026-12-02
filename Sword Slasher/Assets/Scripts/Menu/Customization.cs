using System.Collections;
using TMPro;
using UnityEngine;
using Button = UnityEngine.UI.Button;

public class Customization : MonoBehaviour
{
    [Header("Customizable Sprites")]
    [SerializeField] private GameObject option1;
    [SerializeField] private GameObject option2;
    [SerializeField] private GameObject bucketButton;
    [SerializeField] private GameObject noteButton;
    
    [Header("Sword Options")]
    [SerializeField] private Animator swordAnimator;
    [SerializeField] private GameObject metalSwordButton;


    
    // bought bools
    private bool bucketBought = false;
    private bool noteBought = false;
    private bool metalSwordBought = false;

    [Header("Shop Settings")]
    [SerializeField] private int bucketPrice;
    [SerializeField] private int notePrice;
    [SerializeField] private int metalSwordPrice;
    [SerializeField] private GameObject bucketPurchaseButton;
    [SerializeField] private GameObject notePurchaseButton;
    [SerializeField] private GameObject metalSwordPurchaseButton;
    [SerializeField] private TextMeshProUGUI shopResponse;
    
    //for saving 
    private int selectedOption;
    public int OptionSelected => selectedOption;

    private void Start()
    {
        if (SaveSystem.isContinuing)
        {
            LoadSelectedOption();
        }
        else
        {
            EnableNone();
            EnableWoodSword();
        }

        bucketButton.GetComponent<Button>().interactable = bucketBought;
        noteButton.GetComponent<Button>().interactable = noteBought;
        metalSwordButton.GetComponent<Button>().interactable = metalSwordBought;

        bucketPurchaseButton.GetComponentInChildren<TextMeshProUGUI>().text = bucketBought? "Purchased": $"Purchase: {bucketPrice} Coins";
        notePurchaseButton.GetComponentInChildren<TextMeshProUGUI>().text = noteBought? "Purchased": $"Purchase: {notePrice} Coins";
        metalSwordPurchaseButton.GetComponentInChildren<TextMeshProUGUI>().text =metalSwordBought?  "Purchased": $"Purchase: {metalSwordPrice} Coins";

        bucketPurchaseButton.GetComponent<Button>().interactable = !bucketBought;
        notePurchaseButton.GetComponent<Button>().interactable = !noteBought;
        metalSwordPurchaseButton.GetComponent<Button>().interactable = !metalSwordBought;

        shopResponse.text = "";
    }

    public void PurchaseBucket()
    {
        if (CoinManager.Instance.SpendCoins(bucketPrice))
        {
            bucketBought = true;
            SaveSystem.playerData.cosmeticsBought.Add("bucket");
            bucketButton.GetComponent<Button>().interactable = true;
            bucketPurchaseButton.GetComponent<Button>().interactable = false;
            bucketPurchaseButton.GetComponentInChildren<TextMeshProUGUI>().text = $"Purchased!";
            StartCoroutine(PurchaseSuccess(4));
        }
        else
        {
            StartCoroutine(PurchaseFail(4));
        }
    }

    public void PurchaseNote()
    {
        if (CoinManager.Instance.SpendCoins(notePrice))
        {
            noteBought = true;
            SaveSystem.playerData.cosmeticsBought.Add("note");
            noteButton.GetComponent<Button>().interactable = true;
            notePurchaseButton.GetComponent<Button>().interactable = false;
            notePurchaseButton.GetComponentInChildren<TextMeshProUGUI>().text = $"Purchased!";
            StartCoroutine(PurchaseSuccess(4));
        }
        else
        {
            StartCoroutine(PurchaseFail(4));
        }
    }

    public void PurchaseMetalSword()
    {
        if (CoinManager.Instance.SpendCoins(metalSwordPrice))
        {
            metalSwordBought = true;
            SaveSystem.playerData.cosmeticsBought.Add("metalSword");
            metalSwordButton.GetComponent<Button>().interactable = true;
            metalSwordPurchaseButton.GetComponent<Button>().interactable = false;
            metalSwordPurchaseButton.GetComponentInChildren<TextMeshProUGUI>().text = $"Purchased!";
            StartCoroutine(PurchaseSuccess(4));
        }
        else
        {
            StartCoroutine(PurchaseFail(4));
        }
    }

    public void EnableNone()
    {
        selectedOption = 0;
        option1.SetActive(false);
        option2.SetActive(false);
    }

    public void EnableOption1()
    {
        if (!bucketBought) return;
        selectedOption = 1;
        option1.SetActive(true);

        option2.SetActive(false);
    }

    public void EnableOption2()
    {
        if (!noteBought) return;
        selectedOption = 2;
        option1.SetActive(false);

        option2.SetActive(true);
    }

    public void EnableWoodSword()
    {
        SaveSystem.playerData.swordType = 0;
        swordAnimator.SetBool("MetalSword", false);
        swordAnimator.Play("Idle");
    }

    public void EnableMetalSword()
    {
        if (!metalSwordBought) return;
        SaveSystem.playerData.swordType = 1;
        swordAnimator.SetBool("MetalSword", true);
        swordAnimator.Play("MetalSwordIdle");
    }
    
    public void LoadSelectedOption()
    {

        noteBought = SaveSystem.playerData.cosmeticsBought.Contains("note");
        metalSwordBought = SaveSystem.playerData.cosmeticsBought.Contains("metalSword");
        bucketBought = SaveSystem.playerData.cosmeticsBought.Contains("bucket");
        int savedOption = SaveSystem.playerData.custimization;
        if (savedOption== 1)
        {
            EnableOption1();
        }
        else if (savedOption == 2)
        {
            EnableOption2();
        }
        else
        {
            EnableNone();
        }
        int swordTypeSelected = SaveSystem.playerData.swordType;
        if (swordTypeSelected == 1)
        {
            EnableMetalSword();
        }
        else
        {
            EnableWoodSword();
        }
    }

    private IEnumerator PurchaseSuccess(float i)
    {
        shopResponse.text = "Purchase Successful!";
        yield return new WaitForSecondsRealtime(i);
        shopResponse.text = "";
    }

    private IEnumerator PurchaseFail(float i)
    {
        shopResponse.text = "Purchase Failed";
        yield return new WaitForSecondsRealtime(i);
        shopResponse.text = "";
    }
}
