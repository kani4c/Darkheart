//Credit to @davegamedevelopment on YouTube for initial script
using UnityEngine;
using UnityEngine.AI;

public class enemyAI : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform player;

    public weapon weapon;

    public LayerMask whatIsGround, whatIsPlayer;


    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;


    public float timeBetweenAttacks;
    bool alreadyAttacked;


    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;
    public float travelStartTime = 0;
    public float secondsTillNewPosition = 0;
    public float staticTravelTimeInSeconds = 5;
    public bool isTravelling = false;

    public float health = 100; //These variables will come into play soon
    public float damage;
    public float confidenceReward = 25;
    public bool parryable = true;
    public bool invulnerable = false;
    public bool isResistantToEffects = false;
    public float armor;



    private void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    public void Update()
    {
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInSightRange && !playerInAttackRange) Patroling();
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInAttackRange && playerInAttackRange) AttackPlayer();
    }

    public void TakeDamage( float damage)
    {
        health = health - damage;
        if (health <= 0)
        {
            print("dead");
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
            print("attacking");

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }
}
