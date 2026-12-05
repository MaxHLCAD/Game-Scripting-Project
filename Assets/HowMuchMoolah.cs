using UnityEngine;

public class HowMuchMoolah : MonoBehaviour
{
    [SerializeField] private MoneyandWinLoseConditions moneyAmount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoneyandWinLoseConditions[] tempArray = FindObjectsByType(typeof(MoneyandWinLoseConditions)) as MoneyandWinLoseConditions[];
        moneyScript = tempArray[0];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
