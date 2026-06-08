using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NetworkDropdownManager : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    public GameObject auditory;
    public GameObject brocas;
    public GameObject cen;
    public GameObject dmn;
    public GameObject visual;

    List<string> networkNames = new List<string>()
    {
        "auditory",
        "brocas",
        "cen",
        "dmn",
        "visual"
    };

    void Start()
    {
        dropdown.ClearOptions();

        dropdown.AddOptions(networkNames);

        dropdown.onValueChanged.AddListener(OnDropdownChanged);

        HideAllNetworks();

        auditory.SetActive(true);
    }

    void HideAllNetworks()
    {
        auditory.SetActive(false);
        brocas.SetActive(false);
        cen.SetActive(false);
        dmn.SetActive(false);
        visual.SetActive(false);
    }

    void OnDropdownChanged(int index)
    {
        HideAllNetworks();

        switch(index)
        {
            case 0:
                auditory.SetActive(true);
                break;

            case 1:
                brocas.SetActive(true);
                break;

            case 2:
                cen.SetActive(true);
                break;

            case 3:
                dmn.SetActive(true);
                break;

            case 4:
                visual.SetActive(true);
                break;
        }
    }
}