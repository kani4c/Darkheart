//Credit to @davegamedevelopment on YouTube for initial script
using UnityEngine;

public class weapon : MonoBehaviour
{
    public AmmoUI ammoUiScript;

    public float damage;
    public float timeBetweenShooting, spread, range, reloadTime, timeBetweenShots;
    public float timeBetweenShootingStatic;
    public int magazineSize, bulletsPerTap;
    public bool allowButtonHold;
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

    private void Awake()
    {
        bulletsLeft = magazineSize;
        readyToShoot = true;
    }

    private void Update()
    {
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
            if(timeReloading >= reloadTime)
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

        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out rayHit, range, whatIsEnemy))
        {
            if (rayHit.collider.CompareTag("Enemy"))
            {
                rayHit.collider.GetComponent<enemyAI>().TakeDamage(damage);
            }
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

    private void RaycastLineRender() //???????
    {
        LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.material = new Material(raycastTexture);
        lineRenderer.startColor = raycastColor;
        lineRenderer.endColor = raycastColor;
        lineRenderer.startWidth = raycastSize;
        lineRenderer.endWidth = raycastSize;
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, new Vector3(0, 0, 0));
        lineRenderer.SetPosition(1, new Vector3(10,10,10));
    }
}
