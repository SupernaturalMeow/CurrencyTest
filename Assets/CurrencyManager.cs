using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CurrencyManager : MonoBehaviour
{
    public int CurrentBalance = 0; 
    public TextMeshProUGUI balanceText;
    public GameObject LackFundsPopup;

    private Coroutine PopupCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        UpdateBalanceUI();
        
    }
    public void SellItem(int amount)
    {
        CurrentBalance+=amount;
        UpdateBalanceUI();
    }
    public void BuyUpgrade(int cost)
    {
        if (CurrentBalance >= cost)
        {
            CurrentBalance -= cost;
            UpdateBalanceUI();
        }
        else
        {
            ShowLackFundsPopup();
        }
    }
    void UpdateBalanceUI()
    {
        balanceText.text = "$" + CurrentBalance.ToString();
        
    }

    void ShowLackFundsPopup()
    {
        // Stops timers overlapping when spam clicking
        if (PopupCoroutine != null)
        {
            StopCoroutine(PopupCoroutine);
        }

        PopupCoroutine = StartCoroutine(PopupTimer());
    }

    IEnumerator PopupTimer()
    {
        LackFundsPopup.SetActive(true);       
        yield return new WaitForSeconds(2f);  
        LackFundsPopup.SetActive(false);      
        PopupCoroutine = null;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
