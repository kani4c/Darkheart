using UnityEngine;

public class projectileAge : MonoBehaviour
{
    public GameObject self;
    public SphereCollider sphereCollider;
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
        if (collision.gameObject.TryGetComponent<playerHealth>(out playerHealth healthScript))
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
