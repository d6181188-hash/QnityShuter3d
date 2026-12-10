using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Зброя")]
    public int magazineSize = 30;
    public float fireInterval = 0.11f;
    public float reloadTime = 2.15f;
    public float weaponRange = 180f;
    public float damage = 34f;

    public int CurrentAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    public event Action<int, int, bool> AmmoChanged;

    Animator animator;
    Transform cameraTransform;
    float nextFireTime;
    int playerMask;

    void Awake()
    {
        CurrentAmmo = magazineSize;
    }

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        var player = GetComponent<PlayerController>();
        cameraTransform = player != null ? player.cameraTransform : (Camera.main != null ? Camera.main.transform : null);
        playerMask = ~LayerMask.GetMask("Player");
        NotifyAmmo();
    }

    void Update()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            TryReload();

        bool fireHeld = Mouse.current != null && Mouse.current.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked;
        if (fireHeld)
            TryFire();
    }

    void TryFire()
    {
        if (IsReloading || Time.time < nextFireTime)
            return;

        if (CurrentAmmo <= 0)
        {
            TryReload();
            return;
        }

        CurrentAmmo--;
        nextFireTime = Time.time + fireInterval;
        NotifyAmmo();

        if (animator != null)
            animator.SetTrigger("Fire");

        Transform origin = cameraTransform != null ? cameraTransform : transform;
        Vector3 start = origin.position + origin.forward * 0.15f;
        if (Physics.Raycast(start, origin.forward, out RaycastHit hit, weaponRange, playerMask, QueryTriggerInteraction.Ignore))
        {
            var health = hit.collider.GetComponentInParent<Health>();
            if (health != null)
                health.TakeDamage(damage);
        }

        if (CurrentAmmo <= 0)
            TryReload();
    }

    void TryReload()
    {
        if (IsReloading || CurrentAmmo >= magazineSize)
            return;

        StartCoroutine(ReloadRoutine());
    }

    System.Collections.IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        NotifyAmmo();

        if (animator != null)
            animator.SetTrigger("Reload");

        yield return new WaitForSeconds(reloadTime);

        CurrentAmmo = magazineSize;
        IsReloading = false;
        NotifyAmmo();
    }

    void NotifyAmmo()
    {
        AmmoChanged?.Invoke(CurrentAmmo, magazineSize, IsReloading);
    }
}
