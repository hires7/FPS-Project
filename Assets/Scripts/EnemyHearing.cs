using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyWalker))]
public sealed class EnemyHearing : MonoBehaviour
{
    [SerializeField] private bool logHeardSounds = true;

    private EnemyWalker walker;

    private void Awake()
    {
        walker = GetComponent<EnemyWalker>();
    }

    private void OnEnable()
    {
        NoiseSystem.NoiseEmitted += OnNoiseHeard;
    }

    private void OnDisable()
    {
        NoiseSystem.NoiseEmitted -= OnNoiseHeard;
    }

    private void OnNoiseHeard(NoiseEventData noise)
    {
        if (!walker.isActiveAndEnabled)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, noise.Position);

        if (distance > noise.Radius)
        {
            return;
        }

        walker.Investigate(noise.Position);

        if (logHeardSounds)
        {
            Debug.Log(
                gameObject.name + " heard " + noise.Kind
                + " | Distance: " + distance.ToString("F1")
                + " | Radius: " + noise.Radius,
                this
            );
        }
    }
}
