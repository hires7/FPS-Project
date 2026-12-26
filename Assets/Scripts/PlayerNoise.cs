using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerLocomotion))]
public class PlayerNoise : MonoBehaviour
{
    [Header("Noise Radius")]
    [Min(0f)]
    [SerializeField] private float crouchNoise = 2f;

    [Min(0f)]
    [SerializeField] private float walkNoise = 5f;

    [Min(0f)]
    [SerializeField] private float sprintNoise = 12f;

    [Header("Footsteps")]
    [Min(0.1f)]
    [SerializeField] private float stepDistance = 1.5f;

    private CharacterController controller;
    private PlayerLocomotion locomotion;

    private float distanceTravelled;
    private float currentNoiseRadius;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        locomotion = GetComponent<PlayerLocomotion>();
    }

    private void LateUpdate()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;

        if (!locomotion.IsGrounded || speed < 0.1f)
        {
            currentNoiseRadius = 0f;
            return;
        }

        UpdateNoiseRadius();

        distanceTravelled += speed * Time.deltaTime;

        if (distanceTravelled >= stepDistance)
        {
            EmitFootstep();
            distanceTravelled -= stepDistance;
        }
    }

    private void UpdateNoiseRadius()
    {
        if (locomotion.IsCrouched)
        {
            currentNoiseRadius = crouchNoise;
        }
        else if (locomotion.IsSprinting)
        {
            currentNoiseRadius = sprintNoise;
        }
        else
        {
            currentNoiseRadius = walkNoise;
        }
    }

    private void EmitFootstep()
    {
        NoiseSystem.Emit(
            transform.position,
            currentNoiseRadius,
            gameObject,
            NoiseKind.Footstep
        );
    }

    private void OnDrawGizmos()
    {
        if (currentNoiseRadius <= 0f)
        {
            return;
        }

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            currentNoiseRadius
        );
    }
}