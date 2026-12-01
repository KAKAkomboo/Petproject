using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Whisperer : MonoBehaviour, IDamageable
{
    public enum State { Idle, Patrol, Chase, Dead }

    [Header("Здоров'я")]
    public float health = 2f;
    public GameObject deathEffectPrefab;
    public AudioClip deathClip;

    [Header("Рух")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 4.5f;
    public Transform[] patrolPoints;
    public float patrolWaitTime = 2f;

    [Header("Виявлення")]
    public float detectRange = 14f;
    public float loseRange = 22f;

    [Header("Атака")]
    public float attackRange = 1.6f;
    public float damage = 15f;
    public float attackCooldown = 1.5f;
    public float knockbackForce = 6f;

    public State CurrentState { get; private set; }

    private NavMeshAgent agent;
    private Transform playerTransform;
    private PlayerController playerController;
    private PlayerHealth playerHealth;

    private int patrolIndex;
    private bool waiting;
    private float waitTimer;
    private float repathTimer;
    private float nextAttackTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerTransform = playerController.transform;
            playerHealth = playerController.GetComponent<PlayerHealth>();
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

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (CurrentState == State.Idle)
        {
            if (distance < detectRange)
            {
                SetState(State.Chase);
            }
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

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }

        if (playerController != null)
        {
            Vector3 push = playerTransform.position - transform.position;
            playerController.ApplyKnockback(push, knockbackForce);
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

    public void TakeDamage(float amount)
    {
        if (CurrentState == State.Dead)
        {
            return;
        }

        health -= amount;

        if (health > 0f && CurrentState != State.Chase)
        {
            SetState(State.Chase);
        }

        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        CurrentState = State.Dead;

        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position + Vector3.up, Quaternion.identity);
        }

        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(deathClip, transform.position);
        }

        Destroy(gameObject);
    }
}