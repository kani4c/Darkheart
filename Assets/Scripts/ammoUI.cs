using System;
using TMPro;
using UnityEngine;

public class ammoUI : MonoBehaviour
{
    public weapon weaponScript;
    public TextMeshProUGUI TextMeshPro;
    public string statementWhileReloading;
    private int bulletsLeft;
    private bool isReloading;

    private void Update()
    {
        UpdateUi();
    }

    private void UpdateUi()
    {
        bulletsLeft = weaponScript.bulletsLeft;
        isReloading = weaponScript.reloading;
        if (isReloading)
        {
            TextMeshPro.text = statementWhileReloading;
        }
        else
        {
            TextMeshPro.text = bulletsLeft.ToString();
        }
    }
}
