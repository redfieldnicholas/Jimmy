using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;


public class JimmyClickTarget : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject blinkObject;
    [SerializeField] private float blinkDuration = 0.15f;

    private Coroutine blinkRoutine;

    private void Awake()
    {
        if (blinkObject != null) blinkObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.RegisterClick();
        }

        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        blinkRoutine = StartCoroutine(BlinkOnce());
    }

    private IEnumerator BlinkOnce()
    {
        if (blinkObject != null) blinkObject.SetActive(true);
        yield return new WaitForSeconds(blinkDuration);
        if (blinkObject != null) blinkObject.SetActive(false);
    }
}
