using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Controls all the transition effects, timings, durations, etc. Related to visual.
/// </summary>
public class UITransition : Singleton<UITransition>
{
    public enum TransitionStyle
    {
        Fade,
        DiagonalWipe,
        HorizontalWipe
    }



    [Header("Panel Reference")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Transition Style")]
    [SerializeField] private TransitionStyle transitionStyle;

    [Header("Fade")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeOutDuration = 0.2f;
    [SerializeField] private float fadeHoldDuration = 1f;
    [SerializeField] private float fadeInDuration = 0.2f;

    [Header("Diagonal Wipe")]
    [SerializeField] private Image diagonalWipeImage;
    [SerializeField] private float diagonalEnterDuration = 0.4f;
    [SerializeField] private float diagonalHoldDuration = 1f;
    [SerializeField] private float diagonalExitDuration = 0.4f;

    [Header("Horizontal Wipe")]
    [SerializeField] private Image horizontalWipeImage;
    [SerializeField] private float wipeEnterDuration = 0.2f;
    [SerializeField] private float wipeHoldDuration = 1.5f;
    [SerializeField] private float wipeExitDuration = 0.2f;

    public bool IsPlaying { get; private set; }




    protected override void Awake()
    {
        base.Awake();

        // Prepare transition elements.
        fadeImage.enabled = false;
        diagonalWipeImage.enabled = false;
        horizontalWipeImage.enabled = false;

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }




    // TRANSITION
    public IEnumerator PlayTransition(Action onCovered)
    {
        IsPlaying = true;
        canvasGroup.blocksRaycasts = true;

        switch (transitionStyle)
        {
            case TransitionStyle.Fade:
                yield return FadeTransition(onCovered);
                break;

            case TransitionStyle.DiagonalWipe:
                yield return DiagonalWipeTransition(onCovered);
                break;

            case TransitionStyle.HorizontalWipe:
                yield return HorizontalWipeTransition(onCovered);
                break;
        }

        canvasGroup.blocksRaycasts = false;
        IsPlaying = false;
    }




    // TRANSITIONS

    // FADE
    private IEnumerator FadeTransition(Action onCovered)
    {
        fadeImage.enabled = true;

        // Phase 1: Cover the screen.
        yield return AnimateFade(0f, 1f, fadeOutDuration);

        // Phase 2: Change the menu and hold the covered state.
        onCovered?.Invoke();

        yield return new WaitForSecondsRealtime(fadeHoldDuration);

        // Phase 3: Reveal the new screen.
        yield return AnimateFade(1f, 0f, fadeInDuration);

        fadeImage.enabled = false;
    }

    // DIAGONAL WIPE
    private IEnumerator DiagonalWipeTransition(Action onCovered)
    {
        diagonalWipeImage.enabled = true;

        RectTransform imageRect = diagonalWipeImage.rectTransform;
        RectTransform parentRect = imageRect.parent as RectTransform;

        float screenWidth = parentRect.rect.width;
        float screenHeight = parentRect.rect.height;

        float diagonal = Mathf.Sqrt(
            screenWidth * screenWidth +
            screenHeight * screenHeight
        );

        Vector2 startPosition = new Vector2(-diagonal, -diagonal);
        Vector2 endPosition = new Vector2(diagonal, diagonal);

        imageRect.anchoredPosition = startPosition;

        // Phase 1: Enter.
        yield return AnimateDiagonalWipe(
            startPosition,
            Vector2.zero,
            diagonalEnterDuration
        );

        // Phase 2: Change the menu and hold.
        onCovered?.Invoke();

        yield return new WaitForSecondsRealtime(diagonalHoldDuration);

        // Phase 3: Exit.
        yield return AnimateDiagonalWipe(
            Vector2.zero,
            endPosition,
            diagonalExitDuration
        );

        diagonalWipeImage.enabled = false;
    }

    // HORIZONTAL WIPE
    private IEnumerator HorizontalWipeTransition(Action onCovered)
    {
        horizontalWipeImage.enabled = true;

        RectTransform imageRect = horizontalWipeImage.rectTransform;
        RectTransform parentRect = imageRect.parent as RectTransform;

        imageRect.anchorMin = new Vector2(0.5f, 0.5f);
        imageRect.anchorMax = new Vector2(0.5f, 0.5f);
        imageRect.pivot = new Vector2(0.5f, 0.5f);

        float screenWidth = parentRect.rect.width;
        float screenHeight = parentRect.rect.height;

        float imageAspect = (float)horizontalWipeImage.sprite.texture.width /
                            horizontalWipeImage.sprite.texture.height;

        // Preserve aspect ratio while ensuring the image covers the screen.
        float imageWidth = Mathf.Max(screenWidth, screenHeight * imageAspect);
        float imageHeight = imageWidth / imageAspect;

        imageRect.sizeDelta = new Vector2(imageWidth, imageHeight);
        imageRect.localRotation = Quaternion.identity;

        float offscreenPosition = (screenWidth + imageWidth) * 0.5f;

        // Phase 1: Enter quickly.
        yield return AnimateHorizontalWipe(
            -offscreenPosition,
            0f,
            wipeEnterDuration
        );

        // Phase 2: Change the menu and hold the image.
        onCovered?.Invoke();

        yield return new WaitForSecondsRealtime(wipeHoldDuration);

        // Phase 3: Exit quickly.
        yield return AnimateHorizontalWipe(
            0f,
            offscreenPosition,
            wipeExitDuration
        );

        horizontalWipeImage.enabled = false;
    }




    // ANIMATIONS

    // FADE
    private IEnumerator AnimateFade(float start, float end, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsedTime / duration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            Color imageColor = fadeImage.color;
            imageColor.a = Mathf.Lerp(start, end, easedProgress);
            fadeImage.color = imageColor;

            yield return null;
        }

        Color finalColor = fadeImage.color;
        finalColor.a = end;
        fadeImage.color = finalColor;
    }

    // DIAGONAL WIPE
    private IEnumerator AnimateDiagonalWipe(
    Vector2 start,
    Vector2 end,
    float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsedTime / duration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            diagonalWipeImage.rectTransform.anchoredPosition =
                Vector2.Lerp(start, end, easedProgress);

            yield return null;
        }

        diagonalWipeImage.rectTransform.anchoredPosition = end;
    }

    // HORIZONTAL WIPE
    private IEnumerator AnimateHorizontalWipe(float start, float end, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsedTime / duration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            Vector2 position = horizontalWipeImage.rectTransform.anchoredPosition;
            position.x = Mathf.Lerp(start, end, easedProgress);

            horizontalWipeImage.rectTransform.anchoredPosition = position;

            yield return null;
        }

        Vector2 finalPosition = horizontalWipeImage.rectTransform.anchoredPosition;
        finalPosition.x = end;
        horizontalWipeImage.rectTransform.anchoredPosition = finalPosition;
    }
}
