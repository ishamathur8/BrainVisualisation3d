using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TckDropdownManager : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    public TckLoader loader;

    List<string> tractFiles = new List<string>()
    {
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

    void Start()
    {
        dropdown.ClearOptions();

        List<string> displayNames = new List<string>();

        foreach (string file in tractFiles)
        {
            displayNames.Add(file.Replace(".tck", ""));
        }

        dropdown.AddOptions(displayNames);

        dropdown.onValueChanged.AddListener(OnDropdownChanged);

        OnDropdownChanged(0);
    }

    void OnDropdownChanged(int index)
    {
        loader.LoadTract(tractFiles[index]);
    }
}