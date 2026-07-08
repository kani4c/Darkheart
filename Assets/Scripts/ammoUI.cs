using System;
using TMPro;
using UnityEngine;

public class ammoUI : MonoBehaviour
{
    public weapon weaponScript;
    public TextMeshProUGUI TextMeshPro;
    private int bulletsLeft;
    private bool isReloading;

    private void Update()
    {
        UpdateUi();
    }

    private void UpdateUi()
    {
        bulletsLeft = weaponScript.bulletsLeft;
        TextMeshPro.text = bulletsLeft.ToString();
    }
}
