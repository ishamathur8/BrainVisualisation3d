using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NetworkDropdownManager : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public PopupManager popupManager;

    public GameObject auditory;
    public GameObject language;
    public GameObject cen;
    public GameObject dmn;
    public GameObject visual;

    List<string> networkNames = new List<string>()
    {
        "Network Maps",
        "auditory",
        "language",
        "cen",
        "dmn",
        "visual"
    };

    void Start()
{
    
    dropdown.ClearOptions();

    dropdown.AddOptions(networkNames);

    dropdown.value = 0;
    dropdown.RefreshShownValue();

    dropdown.onValueChanged.AddListener(OnDropdownChanged);

    HideAllNetworks();
}

    void HideAllNetworks()
    {
        auditory.SetActive(false);
        language.SetActive(false);
        cen.SetActive(false);
        dmn.SetActive(false);
        visual.SetActive(false);
    }

    void OnDropdownChanged(int index)
{
    
    HideAllNetworks();

    switch(index)
    {
            case 1:
                auditory.SetActive(true);

                popupManager.ShowPopup(
                    "Auditory processing sound perception network"
                );
                break;

            case 2:
                language.SetActive(true);

                popupManager.ShowPopup(
                    "Speech production and comprehension network"
                );
                break;

            case 3:
                cen.SetActive(true);

                popupManager.ShowPopup(
                    "Central executive fronto-parietal cognitive control network"
                );
                break;

            case 4:
                dmn.SetActive(true);

                popupManager.ShowPopup(
                    "Default mode internal thought network"
                );
                break;

            case 5:
                visual.SetActive(true);

                popupManager.ShowPopup(
                    "Visual processing object recognition network."
                );
                break;
        }
}
}