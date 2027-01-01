using UnityEngine;

[DefaultExecutionOrder(200)]
[RequireComponent(typeof(PlayerInput))]
[DisallowMultipleComponent]
public sealed class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Weapon startingWeapon;

    private PlayerInput input;
    private Weapon currentWeapon;
    private bool hadGameplayControl;
    private bool waitForFireRelease;

    private void Awake()
    {
        input = GetComponent<PlayerInput>();

        if (aimCamera == null)
        {
            aimCamera = Camera.main;
        }

        if (aimCamera == null || startingWeapon == null)
        {
            Debug.LogError("PlayerCombat requires a camera and a starting weapon.", this);
            enabled = false;
            return;
        }

        EquipWeapon(startingWeapon);
    }

    public void EquipWeapon(Weapon weapon)
    {
        if (weapon == null || weapon == currentWeapon)
        {
            return;
        }

        if (currentWeapon != null)
        {
            currentWeapon.Unequip();
        }

        currentWeapon = weapon;
        currentWeapon.Equip(gameObject, aimCamera);
        hadGameplayControl = false;
    }

    private void LateUpdate()
    {
        if (!HasGameplayControl())
        {
            ReleaseControl();
            return;
        }

        // Kliknutie pri návrate do hry nesmie spôsobiť výstrel.
        if (!hadGameplayControl)
        {
            hadGameplayControl = true;
            waitForFireRelease = input.FireHeld || input.FireTriggered;
            return;
        }

        if (waitForFireRelease)
        {
            if (!input.FireHeld && !input.FireTriggered)
            {
                waitForFireRelease = false;
            }

            return;
        }

        currentWeapon.HandleInput(input);
    }

    private bool HasGameplayControl()
    {
        return Application.isFocused
            && input.isActiveAndEnabled
            && Cursor.lockState == CursorLockMode.Locked
            && Time.timeScale > 0f
            && currentWeapon != null
            && currentWeapon.isActiveAndEnabled;
    }

    private void OnDisable()
    {
        ReleaseControl();
    }

    private void ReleaseControl()
    {
        if (hadGameplayControl && currentWeapon != null)
        {
            currentWeapon.CancelAction();
        }

        hadGameplayControl = false;
    }
}
