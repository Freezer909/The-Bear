using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [Header("References")]
    public RectTransform panelHolder; // The object holding all your panels
    public RectTransform initialPanel; // The first panel to show (Title Screen)

    [Header("Settings")]
    public float moveSpeed = 0.5f;
    public Ease animationType = Ease.OutBack;

    private Stack<RectTransform> history = new Stack<RectTransform>();

    void Start()
    {
        // 1. Instantly jump to the initial panel at the start
        // We do this by moving the Holder in the OPPOSITE direction of the panel
        if (initialPanel != null)
        {
            panelHolder.anchoredPosition = -initialPanel.anchoredPosition;
        }

    }

    public void GoToPanel(RectTransform targetPanel)
    {
        // Add current panel to history (Calculated by where the holder is right now)
        // We don't track the 'currentPanel' variable anymore, just the target positions
        history.Push(targetPanel);

        MoveContainer(targetPanel);
    }

    public void GoBack()
    {
        if (history.Count <= 1) return; // Don't go back past the start

        history.Pop(); // Remove current page
        RectTransform previousPanel = history.Peek(); // Look at the previous one

        MoveContainer(previousPanel);
    }

    private void MoveContainer(RectTransform target)
    {
        // THE MAGIC: Move the Holder to the negative position of the target.
        // If Target is at (0, 1080), Holder moves to (0, -1080) to bring it into view.
        panelHolder.DOAnchorPos(-target.anchoredPosition, moveSpeed).SetEase(animationType);
    }
}