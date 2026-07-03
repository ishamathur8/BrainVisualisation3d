using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TckDropdownManager : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public TckLoader loader;
    public PopupManager popupManager;

    List<string> tractFiles = new List<string>()
    {
        "",
        "AF_L.tck",
        "AF_R.tck",
        "CC.tck",
        "CST_L.tck",
        "CST_R.tck",
        "FAT_L.tck",
        "FAT_R.tck",
        "IFOF_L.tck",
        "IFOF_R.tck",
        "ILF_L.tck",
        "ILF_R.tck",
        "OR_L.tck",
        "OR_R.tck",
        "SLF1_L.tck",
        "SLF1_R.tck",
        "SLF2_L.tck",
        "SLF2_R.tck",
        "SLF3_L.tck",
        "SLF3_R.tck"
    };

    Dictionary<string, string> tractDescriptions =
        new Dictionary<string, string>()
    {
        {
            "AF_L.tck",
            "Arcuate Fasciculus- Auditory language semantic processing tract."
        },

        {
            "AF_R.tck",
            "Arcuate Fasciculus- Auditory language semantic processing tract."
        },

        {
            "CC.tck",
            "Corpus Callosum interhemispheric communication bridge."
        },

        {
            "CST_L.tck",
            "Corticospinal- Primary motor voluntary movement tract."
        },

        {
            "CST_R.tck",
            "Corticospinal- Primary motor voluntary movement tract."
        },

        {
            "FAT_L.tck",
            "Frontal Aslant- Speech fluency executive control tract."
        },

        {
            "FAT_R.tck",
            "Frontal Aslant- Speech fluency executive control tract."
        },

        {
            "IFOF_L.tck",
            "Semantic language goal behaviour tract."
        },

        {
            "IFOF_R.tck",
            "Semantic language goal behaviour tract."
        },

        {
            "ILF_L.tck",
            "Visual object recognition semantic tract."
        },

        {
            "ILF_R.tck",
            "Visual object recognition semantic tract."
        },

        {
            "OR_L.tck",
            "Optic Radiation Visual information tract."
        },

        {
            "OR_R.tck",
            "Optic Radiation Visual information tract."
        },

        {
            "SLF1_L.tck",
            "Attention spatial awareness dorsal tract."
        },

        {
            "SLF1_R.tck",
            "Attention spatial awareness dorsal tract."
        },

        {
            "SLF2_L.tck",
            "Working memory cognitive control tract."
        },

        {
            "SLF2_R.tck",
            "Working memory cognitive control tract."
        },

        {
            "SLF3_L.tck",
            "Hand motor grip control tract."
        },

        {
            "SLF3_R.tck",
            "Hand motor grip control tract."
        }
    };

    void Start()
    {
        dropdown.ClearOptions();

        List<string> displayNames = new List<string>();

        displayNames.Add("Tracts");

        for (int i = 1; i < tractFiles.Count; i++)
        {
            displayNames.Add(
                tractFiles[i].Replace(".tck", "")
            );
        }

        dropdown.AddOptions(displayNames);

        dropdown.value = 0;
        dropdown.RefreshShownValue();

        dropdown.onValueChanged.AddListener(OnDropdownChanged);
    }

    void OnDropdownChanged(int index)
    {
        if (index == 0)
        {
            loader.ClearAllTracts();

            if (popupManager != null)
            {
                popupManager.ShowPopup(
                    "Select a tract to visualize white matter pathways."
                );
            }

            return;
        }

        string selectedTract = tractFiles[index];

        loader.LoadTract(selectedTract);

        if (popupManager != null &&
            tractDescriptions.ContainsKey(selectedTract))
        {
            popupManager.ShowPopup(
                tractDescriptions[selectedTract]
            );
        }
    }
}