using UnityEngine;

public class projectileAge : MonoBehaviour
{
    public GameObject self;
    private float timeStartedExisting;
    public float timeAlive;
    public float timeToDestroyAt;
    void Awake()
    {
        timeStartedExisting = Time.time;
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
