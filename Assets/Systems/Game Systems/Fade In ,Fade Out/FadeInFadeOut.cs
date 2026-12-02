using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class FadeInFadeOut : MonoBehaviour
{
    public static FadeInFadeOut Instance;

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] public float fadeDuration = 1.0f; 
   
    public bool isFading;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (canvasGroup != null) canvasGroup.alpha = 0f;
    }

    public void StartFadeIn() => StartCoroutine(FadeRoutine(0f));
    public void StartFadeOut() => StartCoroutine(FadeRoutine(1f));

    private IEnumerator FadeRoutine(float targetAlpha)
    {
        SetUIInteractable(false);


        isFading = true;
        float start = canvasGroup.alpha;
        float time = 0;


        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(start, targetAlpha, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        isFading = false;

        if (targetAlpha == 0f)
        {
            SetUIInteractable(true);
        }
    }

    private void SetUIInteractable(bool state)
    {
        EventSystem ev = FindFirstObjectByType<EventSystem>();
        if (ev != null)

        {
            ev.enabled = state;
        }
    }
}