using UnityEngine;
using DG.Tweening;

public class TitleScreenHandler : MonoBehaviour
{
    [Header("References")]
    public MenuManager menuManager;
    public RectTransform nextPanel;

    [Header("Animation Elements")]
    public RectTransform charLeft;
    public RectTransform charRight;

    // CHANGED: We renamed this variable to be generic
    public CanvasGroup pressKeyVisual;

    [Header("Settings")]
    public float slideDuration = 1f;
    public float offScreenDistance = 1000f;

    private bool canPressKey = false;

    void Start()
    {
        // 1. SETUP
        Vector2 leftEndPos = charLeft.anchoredPosition;
        Vector2 rightEndPos = charRight.anchoredPosition;

        charLeft.anchoredPosition = new Vector2(leftEndPos.x - offScreenDistance, leftEndPos.y);
        charRight.anchoredPosition = new Vector2(rightEndPos.x + offScreenDistance, rightEndPos.y);

        // Make the image invisible at start
        pressKeyVisual.alpha = 0;

        // 2. ANIMATE
        charLeft.DOAnchorPos(leftEndPos, slideDuration).SetEase(Ease.OutBack);

        charRight.DOAnchorPos(rightEndPos, slideDuration).SetEase(Ease.OutBack).SetDelay(0.2f)
            .OnComplete(() =>
            {
                canPressKey = true;
                // Fade the image in and loop it (Blink)
                pressKeyVisual.DOFade(1, 0.5f).SetLoops(-1, LoopType.Yoyo);
            });
    }

    void Update()
    {
        if (canPressKey && Input.anyKeyDown)
        {
            pressKeyVisual.DOKill(); // Stop the blinking
            menuManager.GoToPanel(nextPanel);
            this.enabled = false;
        }
    }
}