using UnityEngine;
using UnityEngine.EventSystems;
public class ButtonSlider : MonoBehaviour
{

    public RectTransform buttonvisual; //put graphic thing here
    public Vector2 hoverOffset = new Vector2(0f, 100f); //however far it moves around


    [Header("Movement")]
    public float speed = 5f;
    private RectTransform movingRt;
    public Vector2 basePosition; //start area
    public Vector2 target; 


    void Awake()
    {
       movingRt = buttonvisual != null ? buttonvisual : GetComponent<RectTransform>();
        basePosition = movingRt.anchoredPosition;
        target = basePosition;
    }
    public void RaiseUp()
    {
        Debug.Log("Enter" + name);
        {
            target = basePosition + hoverOffset;
        }
    }
    public void ReturnDown()
    {
        Debug.Log("Exit" + name);
        {
            target = basePosition;
        }
    }
 
    void Update()
    {
        RectTransform targetRt = buttonvisual != null ? buttonvisual : movingRt;
        targetRt.anchoredPosition = Vector2.Lerp(targetRt.anchoredPosition, target, 1f - Mathf.Exp(-speed * Time.deltaTime));
    }
}

