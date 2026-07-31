using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class WeaponSwap : MonoBehaviour
{
    public weapon weapon;
    public AmmoUI ammoUI;
    public confidence confidence;
    public GameObject gunInUse;
    public GameObject gunStorage;
    private Transform gunStorageTransform;
    private weapon gunInUseWeaponScript;
    private List<Transform> gunStorageArray = new List<Transform>();

    private void Awake()
    {
        gunStorageTransform = gunStorage.transform;
        gunInUseWeaponScript = gunInUse.GetComponent<weapon>();

        for(int i = 0; i < gunStorageTransform.childCount; i++)
        {
            if(gunStorageTransform.GetChild(i) != null)
            {
                Transform gun = gunStorageTransform.GetChild(i);
                gun.GetComponent<weapon>().enabled = false;
                gunStorageArray.Add(gun);
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (gunStorageArray[0] != null)
            {
                SwapValues(gunStorageArray[0].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (gunStorageArray[1] != null)
            {
                SwapValues(gunStorageArray[1].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (gunStorageArray[2] != null)
            {
                SwapValues(gunStorageArray[2].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            if (gunStorageArray[3] != null)
            {
                SwapValues(gunStorageArray[3].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            if (gunStorageArray[4] != null)
            {
                SwapValues(gunStorageArray[4].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            if (gunStorageArray[5] != null)
            {
                SwapValues(gunStorageArray[5].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            if (gunStorageArray[6] != null)
            {
                SwapValues(gunStorageArray[6].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            if (gunStorageArray[7] != null)
            {
                SwapValues(gunStorageArray[7].GetComponent<weapon>());
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            if (gunStorageArray[8] != null)
            {
                SwapValues(gunStorageArray[8].GetComponent<weapon>());
            }
        }
    }

    private void SwapValues(weapon gunReference)
    {
        Debug.Log(gunReference);
        gunInUseWeaponScript.damage = gunReference.damage;
        gunInUseWeaponScript.timeBetweenShooting = gunReference.timeBetweenShootingStatic;
        Debug.Log(gunReference.timeBetweenShootingStatic);
        confidence.InitializeFireRate(gunReference.timeBetweenShootingStatic);
        gunInUseWeaponScript.spread = gunReference.spread;
        gunInUseWeaponScript.range = gunReference.range;
        gunInUseWeaponScript.reloadTime = gunReference.reloadTime;
        gunInUseWeaponScript.magazineSize = gunReference.magazineSize;
        gunInUseWeaponScript.bulletsLeft = gunInUseWeaponScript.magazineSize;
        gunInUseWeaponScript.bulletsPerTap = gunReference.bulletsPerTap;
        gunInUseWeaponScript.allowButtonHold = gunReference.allowButtonHold;
        ammoUI.UpdateUi();
    }
}
