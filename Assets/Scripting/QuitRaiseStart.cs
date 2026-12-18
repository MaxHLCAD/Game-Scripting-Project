using UnityEngine;
using UnityEngine.EventSystems;

public class QuitRaiseStart : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Quit's own visual slide")]
    public RectTransform quitVisual;         
    public Vector2 quitHoverOffset = new Vector2(0f,60f); 

    [Header("Raise Start")]
    public ButtonSlider startSlider;

    [Header("Movement")]
    public float speed = 5f;

    private RectTransform movingRt;
    private Vector2 quitBase;
    private Vector2 quitTarget;

    void Awake()
    {
        movingRt = quitVisual != null ? quitVisual : GetComponent<RectTransform>();
        quitBase = movingRt.anchoredPosition;
        quitTarget = quitBase;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        quitTarget = quitBase + quitHoverOffset; // quit slides around
        if (startSlider != null) startSlider.RaiseUp(); // when the quit goes up the start follows
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        quitTarget = quitBase; //quit goes backd own
        if (startSlider != null) startSlider.ReturnDown(); // start goes to start pt
    }

    void Update()
    {
        movingRt.anchoredPosition = Vector2.Lerp(
            movingRt.anchoredPosition,
            quitTarget,
            1f - Mathf.Exp(-speed * Time.unscaledDeltaTime)
        );
    }
}