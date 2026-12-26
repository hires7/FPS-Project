using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Health), typeof(CharacterController))]
public sealed class EnemyRagdoll : MonoBehaviour
{
    [Min(0f)]
    [SerializeField] private float despawnDelay = 15f;

    private Health health;
    private Animator animator;
    private Rigidbody[] bones;

    private void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("EnemyRagdoll: na objekte Visual chýba Animator.", this);
            enabled = false;
            return;
        }

        bones = animator.GetComponentsInChildren<Rigidbody>(true);

        if (bones.Length == 0)
        {
            Debug.LogError("EnemyRagdoll: najprv vytvor ragdoll cez Ragdoll Wizard.", this);
            enabled = false;
            return;
        }

        SetRagdollActive(false);
    }

    private void OnEnable()
    {
        health.Died += OnDied;
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
    }

    private void OnDied(Health owner)
    {
        // EnemyWalker sa vypína sám cez rovnakú udalosť Died.
        EnemyHearing hearing = GetComponent<EnemyHearing>();
        if (hearing != null)
        {
            hearing.enabled = false;
        }

        GetComponent<CharacterController>().enabled = false;
        animator.enabled = false;

        // Hitboxy vznikajú až počas Awake v EnemyHitboxRig.
        foreach (DamageHitbox hitbox in GetComponentsInChildren<DamageHitbox>())
        {
            hitbox.gameObject.SetActive(false);
        }

        SetRagdollActive(true);
        Destroy(gameObject, despawnDelay);
    }

    private void SetRagdollActive(bool active)
    {
        foreach (Rigidbody bone in bones)
        {
            // Meníme iba collidery priamo na kosti. Hitboxy sú na jej potomkoch.
            foreach (Collider boneCollider in bone.GetComponents<Collider>())
            {
                boneCollider.enabled = active;
            }

            bone.isKinematic = !active;
        }
    }
}
