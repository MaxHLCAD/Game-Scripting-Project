using UnityEngine;
using UnityEngine.EventSystems;
public class SliderStart : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public RectTransform buttonvisual; //put graphic thing here
    public Vector2 hoverOffset = new Vector2(0f, 100f); //however far it moves around
    public void RaiseUp() { target = basePosition + hoverOffset; }
    public void ReturnDown() { target = basePosition; }

    [Header("Positioning (local anchoredPosition)")]
    public Vector2 basePosition; //start area
    public Vector2 hoverPosition; //slides around to whatever the hovering area is

    [Header("Movement")]
    public float speed = 5f; //speed of however fast its gonna move around
    private RectTransform rt;
    private Vector2 target;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        basePosition = rt.anchoredPosition;
        hoverPosition = basePosition + hoverOffset;
        target = basePosition;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Enter" + name);
        {
            target = hoverPosition;
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Exit" + name);
        {
            target = basePosition;
        }
    }
    void Update()
    {
        RectTransform targetRt = buttonvisual != null ? buttonvisual : rt;
        targetRt.anchoredPosition = Vector2.Lerp(targetRt.anchoredPosition, target, 1f - Mathf.Exp(-speed * Time.deltaTime));
    }
}

