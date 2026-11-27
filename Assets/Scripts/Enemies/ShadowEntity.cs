using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ShadowEntity : MonoBehaviour
{
    public enum State { Idle, Patrol, Chase, Dead }

    [Header("Здоров'я")]
    public float health = 1f;
    public GameObject dissipateEffectPrefab;
    public AudioClip dissipateClip;

    [Header("Рух")]
    public float patrolSpeed = 0.8f;
    public float chaseSpeed = 1.6f;
    public Transform[] patrolPoints;
    public float patrolWaitTime = 2f;

    [Header("Виявлення")]
    public float detectRange = 12f;
    public float loseRange = 18f;

    [Header("Атака")]
    public float touchRange = 1.3f;
    public float sanityDamage = 20f;
    public float knockbackForce = 9f;
    public float attackCooldown = 2f;
    public float stunAfterAttack = 1f;
    public float healthDamage = 15f;
    public float petrificationDamage = 10f;

    public State CurrentState { get; private set; }

    private NavMeshAgent agent;
    private Transform playerTransform;
    private PlayerController playerController;
    private PlayerSanity playerSanity;
    private PlayerHealth playerHealth;
    private PlayerPetrification playerPetrification;

    private int patrolIndex;
    private bool waiting;
    private float waitTimer;
    private float repathTimer;
    private float nextAttackTime;
    private float stunTimer;
    

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerTransform = playerController.transform;
            playerSanity = playerController.GetComponent<PlayerSanity>();
            playerHealth = playerController.GetComponent<PlayerHealth>();
            playerPetrification = playerController.GetComponent<PlayerPetrification>();
        }

        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            SetState(State.Patrol);
            GoToPatrolPoint();
        }
        else
        {
            SetState(State.Idle);
        }
    }

    void Update()
    {
        if (CurrentState == State.Dead || playerTransform == null || !agent.isOnNavMesh)
        {
            return;
        }

        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            agent.isStopped = true;
            return;
        }
        agent.isStopped = false;

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (CurrentState == State.Idle)
        {
            UpdateIdle(distance);
        }
        else if (CurrentState == State.Patrol)
        {
            UpdatePatrol(distance);
        }
        else if (CurrentState == State.Chase)
        {
            UpdateChase(distance);
        }
    }


    void UpdateIdle(float distance)
    {
        if (distance < detectRange)
        {
            SetState(State.Chase);
        }
    }

    void UpdatePatrol(float distance)
    {
        if (distance < detectRange)
        {
            SetState(State.Chase);
            return;
        }

        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                GoToPatrolPoint();
            }
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            waiting = true;
            waitTimer = patrolWaitTime;
        }
    }

    void UpdateChase(float distance)
    {
        if (distance > loseRange)
        {
            if (patrolPoints != null && patrolPoints.Length > 0)
            {
                SetState(State.Patrol);
                GoToPatrolPoint();
            }
            else
            {
                agent.ResetPath();
                SetState(State.Idle);
            }
            return;
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            agent.SetDestination(playerTransform.position);
            repathTimer = 0.25f;
        }

        if (distance <= touchRange && Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void SetState(State newState)
    {
        CurrentState = newState;

        if (agent == null)
        {
            return;
        }

        if (newState == State.Chase)
        {
            agent.speed = chaseSpeed;
        }
        else if (newState == State.Patrol)
        {
            agent.speed = patrolSpeed;
        }
    }

    void GoToPatrolPoint()
    {
        if (patrolPoints.Length == 0 || patrolPoints[patrolIndex] == null)
        {
            return;
        }
        agent.SetDestination(patrolPoints[patrolIndex].position);
    }


    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;
        stunTimer = stunAfterAttack;

        if (playerSanity != null)
        {
            playerSanity.LoseSanity(sanityDamage);
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(healthDamage);
        }

        if (playerPetrification != null)
        {
            playerPetrification.AddPetrification(petrificationDamage);
        }

        if (playerController != null)
        {
            Vector3 pushDirection = playerTransform.position - transform.position;
            playerController.ApplyKnockback(pushDirection, knockbackForce);
        }
    }


    public void TakeDamage(float amount)
    {
        if (CurrentState == State.Dead)
        {
            return;
        }

        health -= amount;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        CurrentState = State.Dead;

        if (dissipateEffectPrefab != null)
        {
            Instantiate(dissipateEffectPrefab, transform.position + Vector3.up, Quaternion.identity);
        }

        if (dissipateClip != null)
        {
            AudioSource.PlayClipAtPoint(dissipateClip, transform.position);
        }

        Destroy(gameObject);
    }
}