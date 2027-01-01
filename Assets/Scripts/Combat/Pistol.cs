using UnityEngine;

[RequireComponent(typeof(Animator), typeof(AudioSource))]
public sealed class Pistol : Weapon
{
    [Header("Weapon")]
    [Min(0.1f)]
    [SerializeField] private float damage = 25f;

    [Min(0.1f)]
    [SerializeField] private float range = 100f;

    [Min(0.1f)]
    [SerializeField] private float shotsPerSecond = 4f;

    [SerializeField] private bool automaticFire;
    [SerializeField] private LayerMask hitMask = Physics.DefaultRaycastLayers;

    [Header("Audio")]
    [SerializeField] private AudioClip gunshotSound;

    [Header("UI")]
    [SerializeField] private GameObject crosshair;

    [Header("Stealth")]
    [SerializeField] private bool suppressed;

    [Min(0f)]
    [SerializeField] private float gunshotNoiseRadius = 35f;

    [Min(0f)]
    [SerializeField] private float suppressedNoiseRadius = 8f;

    [Min(0f)]
    [SerializeField] private float impactNoiseRadius = 4f;

    [Header("Effects")]
    [SerializeField] private GameObject bulletImpactPrefab;

    private float nextShotTime;
    private bool isAiming;

    public override void HandleInput(PlayerInput input)
    {
        bool aimChanged = isAiming != input.AimHeld;
        isAiming = input.AimHeld;

        if (aimChanged && crosshair != null)
        {
            crosshair.SetActive(!isAiming);
        }

        bool wantsToFire = input.FireTriggered;

        if (automaticFire)
        {
            wantsToFire = input.FireHeld;
        }

        if (wantsToFire && Time.time >= nextShotTime)
        {
            Fire();
            return;
        }

        if (aimChanged)
        {
            PlayAimTransition();
        }
    }

    private void PlayAimTransition()
    {
        if (isAiming)
        {
            PlayAnimation("Base Layer.Aim_In");
        }
        else
        {
            PlayAnimation("Base Layer.Aim_Out");
        }
    }

    public override void CancelAction()
    {
        if (isAiming)
        {
            isAiming = false;
            PlayAnimation("Base Layer.Idle");
        }

        if (crosshair != null)
        {
            crosshair.SetActive(true);
        }
    }

    private void Fire()
    {
        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);

        if (isAiming)
        {
            PlayAnimation("Base Layer.Aim_Fire");
        }
        else
        {
            PlayAnimation("Base Layer.Fire");
        }

        PlaySound(gunshotSound);
        EmitGunshotNoise();
        PerformRaycast();
    }

    private void EmitGunshotNoise()
    {
        float noiseRadius = gunshotNoiseRadius;

        if (suppressed)
        {
            noiseRadius = suppressedNoiseRadius;
        }

        // Pôvodný zdroj hluku je hráč, aj keď je pištoľ pod kamerou.
        NoiseSystem.Emit(Owner.transform.position, noiseRadius, Owner, NoiseKind.Gunshot);
    }

    private void PerformRaycast()
    {
        Ray ray = AimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            range,
            hitMask,
            QueryTriggerInteraction.Collide
        ))
        {
            return;
        }

        ShowImpact(hit.point);
        NoiseSystem.Emit(hit.point, impactNoiseRadius, Owner, NoiseKind.Impact);

        IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            target.TakeDamage(damage);
        }
    }

    private void ShowImpact(Vector3 point)
    {
        if (bulletImpactPrefab == null)
        {
            return;
        }

        GameObject impact = Instantiate(bulletImpactPrefab, point, Quaternion.identity);
        Destroy(impact, 5f);
    }

    private void OnValidate()
    {
        damage = Mathf.Max(0.1f, damage);
        range = Mathf.Max(0.1f, range);
        shotsPerSecond = Mathf.Max(0.1f, shotsPerSecond);
        gunshotNoiseRadius = Mathf.Max(0f, gunshotNoiseRadius);
        suppressedNoiseRadius = Mathf.Max(0f, suppressedNoiseRadius);
        impactNoiseRadius = Mathf.Max(0f, impactNoiseRadius);
    }
}
