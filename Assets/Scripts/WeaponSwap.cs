using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class WeaponSwap : MonoBehaviour
{
    public weapon weapon;
    public AmmoUI ammoUI;
    public confidence confidence;
    public GameObject gunInUse;
    public MeshFilter gunInUseMesh;
    public GameObject gunStorage;
    private Transform gunStorageTransform;
    private weapon gunInUseWeaponScript;
    private List<Transform> gunStorageArray = new List<Transform>();
    private KeyCode lastWeaponSwappedTo;

    private void Awake()
    {
        lastWeaponSwappedTo = KeyCode.Alpha1;
        gunStorageTransform = gunStorage.transform;
        gunInUseWeaponScript = gunInUse.GetComponent<weapon>();

        for (int i = 0; i < gunStorageTransform.childCount; i++)
        {
            if (gunStorageTransform.GetChild(i) != null)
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
            swapToGun(gunStorageArray[0], 0, KeyCode.Alpha1);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            swapToGun(gunStorageArray[1], 1, KeyCode.Alpha2);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            swapToGun(gunStorageArray[2], 2, KeyCode.Alpha3);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            swapToGun(gunStorageArray[3], 3, KeyCode.Alpha4);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            swapToGun(gunStorageArray[4], 4, KeyCode.Alpha5);
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            swapToGun(gunStorageArray[5], 5, KeyCode.Alpha6);
        }

        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            swapToGun(gunStorageArray[6], 6, KeyCode.Alpha7);
        }

        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            swapToGun(gunStorageArray[7], 7, KeyCode.Alpha8);
        }

        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            swapToGun(gunStorageArray[8], 8, KeyCode.Alpha9);
        }
    }

    private void swapToGun(Transform gunObject, int index, KeyCode input)
    {
        if(lastWeaponSwappedTo != input)
        {
            lastWeaponSwappedTo = input;
            if (gunStorageArray[index] != null)
            {
                weapon gun = gunObject.GetComponent<weapon>();
                gunInUseMesh.mesh = gunObject.GetComponent<MeshFilter>().mesh;
                gunInUseWeaponScript.damage = gun.damage;
                gunInUseWeaponScript.timeBetweenShooting = gun.timeBetweenShootingStatic;
                gunInUseWeaponScript.spread = gun.spread;
                gunInUseWeaponScript.range = gun.range;
                gunInUseWeaponScript.reloadTime = gun.reloadTime;
                gunInUseWeaponScript.magazineSize = gun.magazineSize;
                gunInUseWeaponScript.bulletsLeft = gunInUseWeaponScript.magazineSize;
                gunInUseWeaponScript.bulletsPerTap = gun.bulletsPerTap;
                gunInUseWeaponScript.allowButtonHold = gun.allowButtonHold;
                ammoUI.UpdateUi();
                confidence.InitializeFireRate(gun.timeBetweenShootingStatic);
            }
        }
    }
}
