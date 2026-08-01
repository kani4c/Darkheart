//Credit to @davegamedevelopment on YouTube for initial script
using UnityEngine;
using UnityEngine.AI;

public class enemyAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public MeshRenderer meshRenderer;
    public CapsuleCollider meshCollider;
    public confidence confidenceScript;
    public Object self;
    public GameObject projectile;
    public LayerMask whatIsGround, whatIsPlayer;

    private Vector3 walkPoint;
    private bool walkPointSet;
    public float walkPointRange;

    public float timeBetweenAttackMinimumRange;
    public float timeBetweenAttackMaximumRange;

    private bool alreadyAttacked;


    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;
    private float travelStartTime = 0;
    private float secondsTillNewPosition = 0;
    public float staticTravelTimeInSeconds = 5;
    private bool isTravelling = false;
    public float projectileForwardMomentum;
    public float projectileUpwardMomentum;

    private float health = 100;
    public float staticHealth = 100;
    private float damage;
    public float staticDamage;
    public int confidenceReward = 25;
    public bool parryable = true;
    public bool invulnerable = false;
    public bool isResistantToEffects = false;
    private float armor;
    public float staticArmor;

    private bool dead = false;



    private void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    public void Update()
    {
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInSightRange && !playerInAttackRange && !dead)
        {
            Patroling();
        }
        if (playerInSightRange && !playerInAttackRange && !dead)
        {
            ChasePlayer();
        }
        if (playerInAttackRange && playerInAttackRange && !dead)
        {
            AttackPlayer();
        }
    }

    public void TakeDamage(float damage)
    {
        health = health - damage;
        if (health <= 0)
        {
            meshRenderer.enabled = false;
            meshCollider.enabled = false;
            confidenceScript.addConfidence(confidenceReward);
            dead = true;
        }
    }

    private void Patroling()
    {
        if (!walkPointSet)
        {
            SearchWalkPoint();
        }

        if (walkPointSet && !isTravelling)
        {
            agent.SetDestination(walkPoint);
            isTravelling = true;
            travelStartTime = Time.time;
        }
        else
            if (isTravelling)
            {
                secondsTillNewPosition = Time.time - travelStartTime;
                if (secondsTillNewPosition >= staticTravelTimeInSeconds)
                {
                    isTravelling = false;
                }
            }

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if (distanceToWalkPoint.magnitude < 1f)
        {
            walkPointSet = false;
        }
    }
    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
            walkPointSet = true;
    }

    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        agent.SetDestination(transform.position);

        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            Rigidbody rb = Instantiate(projectile, transform.position, Quaternion.identity).GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * projectileForwardMomentum, ForceMode.Impulse);
            rb.AddForce(transform.up * projectileUpwardMomentum, ForceMode.Impulse);
            projectileAge projectileScript = rb.GetComponent<projectileAge>();
            projectileScript.enemyDamage = staticDamage;

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), Random.Range(timeBetweenAttackMinimumRange, timeBetweenAttackMaximumRange));
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }
}
