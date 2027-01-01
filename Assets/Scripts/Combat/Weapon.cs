using UnityEngine;

[DisallowMultipleComponent]
public abstract class Weapon : MonoBehaviour
{
    protected GameObject Owner { get; private set; }
    protected Camera AimCamera { get; private set; }

    private Animator animator;
    private AudioSource audioSource;

    public void Equip(GameObject owner, Camera aimCamera)
    {
        Owner = owner;
        AimCamera = aimCamera;
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        gameObject.SetActive(true);
    }

    public void Unequip()
    {
        CancelAction();
        gameObject.SetActive(false);
    }

    public abstract void HandleInput(PlayerInput input);

    public virtual void CancelAction()
    {
        // Zbrane s rozpracovanou akciou ju tu môžu zrušiť.
    }

    protected void PlayAnimation(string stateName)
    {
        if (animator != null && animator.isActiveAndEnabled)
        {
            animator.Play(stateName, 0, 0f);
        }
    }

    protected void PlaySound(AudioClip clip)
    {
        if (audioSource != null && audioSource.isActiveAndEnabled && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
