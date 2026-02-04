using UnityEngine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using JetBrains.Annotations;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI CookieAttuali;
    public TextMeshProUGUI ProduzioneCookie;
    public Button AcquistoCookie;
    public TextMeshProUGUI AcquistoCookieText;
    public Button AcquistoVittoria ;
    public TextMeshProUGUI AcquistoVittoriaText;
    public GameObject Vittoria;

    public void Awake()
    {
        Vittoria.SetActive(false);

    }
    public void UpdateUI(float score,int costo,float produzione)
    {
        CookieAttuali.text= "Cookies: " + Mathf.FloorToInt(score);
        ProduzioneCookie.text = "Cookies/s: \n"  + produzione.ToString();
        AcquistoCookieText.text = "+1 Cursore    " + costo.ToString();

        if(score >= costo)
        {
            AcquistoCookie.interactable = true;

        }
        else
        {
            AcquistoCookie.interactable = false;
        }
        if (score >= 400)
        {
            AcquistoVittoria.interactable = true;

        }
        else
        {
            AcquistoVittoria.interactable = false;
        }
        


    }
    public void ShowWin()
    {
        Vittoria.gameObject.SetActive(true);
    }

}
