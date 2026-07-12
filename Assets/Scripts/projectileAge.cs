using UnityEngine;

public class projectileAge : MonoBehaviour
{
    public GameObject self;
    public SphereCollider sphereCollider;
    public playerHealth healthScript;
    public string nameOfPlayerObject;
    private float timeStartedExisting;
    public float timeAlive;
    public float timeToDestroyAt;
    public float enemyDamage;
    void Awake()
    {
        timeStartedExisting = Time.time;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == nameOfPlayerObject)
        {
            healthScript.takeDamage(enemyDamage);
        }
    }

    void Update()
    {
        timeAlive = Time.time - timeStartedExisting;

        if(timeAlive >= timeToDestroyAt)
        {
            Destroy(self);
        }
    }
}
