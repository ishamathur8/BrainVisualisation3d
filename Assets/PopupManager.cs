using TMPro;
using UnityEngine;
using System.Collections;

public class PopupManager : MonoBehaviour
{
    public GameObject popupPanel;
    public TMP_Text popupText;

    Coroutine currentPopup;

    void Start()
    {
        popupPanel.SetActive(false);
    }

    public void ShowPopup(string message)
    {
        if (currentPopup != null)
            StopCoroutine(currentPopup);

        currentPopup =
            StartCoroutine(ShowPopupRoutine(message));
    }

    IEnumerator ShowPopupRoutine(string message)
    {
        popupPanel.SetActive(true);

        popupText.text = message;

        yield return new WaitForSeconds(10f);

        popupPanel.SetActive(false);
    }
}