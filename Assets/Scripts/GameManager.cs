using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public UIManager uiManager;
    int costoAcquisto = 15;
    public float score= 0;
    public float produzione;
    public bool isWin = false;
    int cursori = 0;
    public GameObject cursorePrefab;
    public void AddScore(float clickValue)
    {
        if (isWin)
        {
            return;
        }
        score= score+clickValue;
        uiManager.UpdateUI(score, costoAcquisto,produzione);
    }
    public void Win()
    {
        score -= 400;
        uiManager.UpdateUI(score, costoAcquisto,produzione);
        uiManager.ShowWin();
        Time.timeScale = 0;
        isWin = true;
    }
    public void AddCursori()
    {
        if (isWin)
        {
            return;
        }
        if (cursori < 20)
        {
            GameObject g = Instantiate(cursorePrefab);
            g.GetComponent<AutoClicker>().Init(this);
            cursori++;
            score = score - costoAcquisto;
            costoAcquisto = (int)(costoAcquisto * 1.15f);
            produzione += 0.4f;
            uiManager.UpdateUI(score, costoAcquisto,produzione);
        }
        
    }
}
