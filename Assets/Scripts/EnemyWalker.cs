using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController), typeof(Health))]
public sealed class EnemyWalker : MonoBehaviour
{
    private enum EnemyState
    {
        Patrol,
        Investigate,
        Search
    }

    [SerializeField] private Animator animator;

    [Header("Patrol")]
    [Min(0.1f)]
    [SerializeField] private float walkSpeed = 1.6f;
    [SerializeField] private Vector3 patrolOffset = new Vector3(0f, 0f, 7f);
    [Min(0f)]
    [SerializeField] private float waitAtEnd = 0.75f;
    [Min(1f)]
    [SerializeField] private float turnSpeed = 360f;
    [Min(0.01f)]
    [SerializeField] private float arrivalDistance = 0.1f;

    [Header("Investigation")]
    [Min(0.1f)]
    [SerializeField] private float investigateDistance = 1.2f;
    [Min(0f)]
    [SerializeField] private float searchTime = 4f;

    [Header("Animation")]
    [Range(0f, 1f)]
    [SerializeField] private float walkingAnimationSpeed = 0.55f;

    private CharacterController controller;
    private Health health;
    private EnemyState state = EnemyState.Patrol;

    private Vector3 pointA;
    private Vector3 pointB;
    private Vector3 patrolTarget;
    private Vector3 noisePosition;

    private float waitTimer;
    private float verticalVelocity;
    private float blockedTime;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        pointA = transform.position;
        pointB = pointA + transform.TransformVector(patrolOffset);
        patrolTarget = pointB;
    }

    private void OnEnable()
    {
        health.Died += OnDied;
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
    }

    // EnemyHearing sem posiela iba pozíciu posledného zachyteného zvuku.
    public void Investigate(Vector3 position)
    {
        if (!isActiveAndEnabled || health.IsDead)
        {
            return;
        }

        noisePosition = position;
        state = EnemyState.Investigate;
        waitTimer = 0f;
        blockedTime = 0f;
    }

    private void Update()
    {
        if (health.IsDead || Time.deltaTime <= 0f)
        {
            return;
        }

        Vector3 movement = GetHorizontalMovement();
        Move(movement);
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        bool isMoving = velocity.magnitude > 0.05f;

        CheckBlockedMovement(isMoving);
        UpdateAnimation(isMoving);
    }

    private Vector3 GetHorizontalMovement()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return Vector3.zero;
        }

        if (state == EnemyState.Search)
        {
            state = EnemyState.Patrol;
        }

        // Po preskúmaní pokračujeme k pôvodnému bodu hliadky.
        Vector3 target = patrolTarget;
        float stoppingDistance = arrivalDistance;

        if (state == EnemyState.Investigate)
        {
            target = noisePosition;
            stoppingDistance = investigateDistance;
        }

        Vector3 offset = target - transform.position;
        offset.y = 0f;

        if (offset.magnitude <= stoppingDistance)
        {
            if (state == EnemyState.Investigate)
            {
                StartSearch();
            }
            else
            {
                SwitchPatrolTarget();
            }

            return Vector3.zero;
        }

        Quaternion rotation = Quaternion.LookRotation(offset);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, rotation, turnSpeed * Time.deltaTime
        );

        return Vector3.ClampMagnitude(offset, walkSpeed * Time.deltaTime);
    }

    private void SwitchPatrolTarget()
    {
        if (patrolTarget == pointA)
        {
            patrolTarget = pointB;
        }
        else
        {
            patrolTarget = pointA;
        }

        waitTimer = waitAtEnd;
    }

    private void StartSearch()
    {
        state = EnemyState.Search;
        waitTimer = searchTime;
        blockedTime = 0f;
    }

    private void Move(Vector3 movement)
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
        }

        movement.y = verticalVelocity * Time.deltaTime;
        controller.Move(movement);
    }

    private void CheckBlockedMovement(bool isMoving)
    {
        // Ak sa NPC nedostane priamo k hluku, preskúma miesto, kam došlo.
        if (state == EnemyState.Investigate && !isMoving)
        {
            blockedTime += Time.deltaTime;
            if (blockedTime >= 1f)
            {
                StartSearch();
            }
        }
        else
        {
            blockedTime = 0f;
        }
    }

    private void UpdateAnimation(bool isMoving)
    {
        if (animator == null)
        {
            return;
        }

        float speed = 0f;
        if (isMoving)
        {
            speed = walkingAnimationSpeed;
        }

        animator.SetFloat("Speed", speed, 0.12f, Time.deltaTime);
        animator.SetBool("IsCrouching", false);
        animator.SetBool("IsGrounded", controller.isGrounded);
    }

    private void OnDied(Health owner)
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
        }

        enabled = false;
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || !isActiveAndEnabled)
        {
            return;
        }

        Gizmos.color = Color.green;
        if (state == EnemyState.Investigate)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, noisePosition);
            Gizmos.DrawWireSphere(noisePosition, 0.3f);
        }
        else if (state == EnemyState.Search)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
        }

        Gizmos.DrawSphere(transform.position + Vector3.up * 2.7f, 0.15f);
    }
}
