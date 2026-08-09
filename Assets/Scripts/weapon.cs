//Credit to @davegamedevelopment on YouTube for initial script
using UnityEngine;

public class weapon : MonoBehaviour
{
    public AmmoUI ammoUiScript;

    public float damage;
    public float timeBetweenShooting, spread, range, reloadTime, timeBetweenShots;
    public float timeBetweenShootingStatic;
    public int magazineSize, bulletsPerTap;
    public bool allowButtonHold, isProjectileBased;
    public int bulletsLeft; //Public because of ammo UI
    private int bulletsShot;

    private bool shooting, readyToShoot;
    public bool reloading; //Public because of ammo UI
    private float timeReloading;
    private float reloadStartTime;

    public confidence confidenceScript;
    public Camera fpsCam;
    public Transform attackPoint;
    public RaycastHit rayHit;
    public LayerMask whatIsEnemy;

    public Color raycastColor;
    public Material raycastTexture;
    public float raycastSize;
    public LineRenderer lineRenderer;
    public Transform barrelReference;
    public float timeToShowRaycastFor;
    private float timeRaycastIsShown = 0;
    private bool raycastVisibilityDecay = false;

    private void Awake()
    {
        bulletsLeft = magazineSize;
        readyToShoot = true;
    }

    private void Update()
    {
        if (Time.time >= timeRaycastIsShown + timeToShowRaycastFor && raycastVisibilityDecay)
        {
            lineRenderer.enabled = false;
            raycastVisibilityDecay = false;
        }
        myInput();
    }

    private void myInput()
    {

        timeBetweenShooting = confidenceScript.timeBetweenShootingConfidence;

        if (allowButtonHold) shooting = Input.GetKey(KeyCode.Mouse0);
        else shooting = Input.GetKeyDown(KeyCode.Mouse0);

        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !reloading)
        {
            reloading = true;
            timeReloading = 0;
            reloadStartTime = Time.time;
            ammoUiScript.UpdateUi();
        }

        if (readyToShoot && shooting && !reloading && bulletsLeft > 0)
        {
            bulletsShot = bulletsPerTap;
            Shoot();
        }

        if (reloading)
        {
            timeReloading = Time.time - reloadStartTime;
            if (timeReloading >= reloadTime)
            {
                Reload();
            }
        }
    }


    private void Shoot()
    {
        readyToShoot = false;
        //Spread
        float x = Random.Range(-spread, spread);
        float y = Random.Range(-spread, spread);

        //Calculate direction with spread
        Vector3 direction = fpsCam.transform.forward + new Vector3(x, y, 0);

        if (isProjectileBased)
        {

        }
        else
        {
            if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out rayHit, range))
            {
                damageEnemy(false);
            }
            RaycastLineRender(rayHit.point);
        }

        bulletsLeft--;
        bulletsShot--;

        Invoke("ResetShot", timeBetweenShooting);

        if (bulletsShot > 0 && bulletsLeft > 0)
        {
            Invoke("Shoot", timeBetweenShots);
        }
        ammoUiScript.UpdateUi();
    }

    private void ResetShot()
    {
        readyToShoot = true;
    }

    private void Reload()
    {
        bulletsLeft = magazineSize;
        reloading = false;
        ammoUiScript.UpdateUi();
    }

    //Deconstruct this method, its unessecary and does repetitive logic calls when that evaluation is already done in Shoot()
    private void damageEnemy(bool isProjectileBased)
    {
        if (isProjectileBased)
        {
            //collision damage code thingamajigy goes here
        }
        else
        {
            if (rayHit.collider.CompareTag("Enemy"))
            {
                rayHit.collider.GetComponent<enemyAI>().TakeDamage(damage);
            }
        }
    }

    private void RaycastLineRender(Vector3 endPoint) //i fucking hate linerender this shit sucks
    {
        lineRenderer.SetPosition(0, barrelReference.position);
        lineRenderer.SetPosition(1, endPoint);
        lineRenderer.enabled = true;
        raycastVisibilityDecay = true;
        timeRaycastIsShown = Time.time;
    }
}