using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public MoneyandWinLoseConditions moneyScript;

    void Start()
    {
        //Grabbing money script
        MoneyandWinLoseConditions[] tempArray = FindObjectsByType(typeof(MoneyandWinLoseConditions)) as MoneyandWinLoseConditions[];
        moneyScript = tempArray[0];
    }

    public void ResetEverything()
    {
        if (LoseCondition.Instance != null)
        {
            LoseCondition.Instance.ResetScore();
        }
        SceneManager.LoadScene("CasinoScene");

        moneyScript.Reset();
    }
}