using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.VFX;

public class PlayerAttack : MonoBehaviour
{
    [System.Serializable]
    public struct WeaponSlot
    {
        public string weaponName;
        public GameObject weaponInHand;
        public GameObject pickupPrefab;
        public int animatorWeaponTypeID;
        public Button weaponButton;
        public Transform muzzlePoint;
        public VisualEffect slashVFX;
        public bool isGrenade; 
        [HideInInspector] public int grenadeCount;
        [HideInInspector] public WeaponData weaponData;
    }
    public static Transform CurrentMuzzlePoint { get; private set; }

    [Header("All Possible Weapons")]
    [SerializeField] private List<WeaponSlot> totalWeaponList;

    [Header("UI Dynamic Layout")]
    [SerializeField] private Transform uiButtonParent;

    private List<WeaponSlot> collectedInventory = new List<WeaponSlot>();
    private InputAction attackAction;
    private Animator attackAnimator;
    private int currentInventoryIndex = -1;
    public static event Action<bool> OnAttackStateChanged;

    public static event Action<string> OnWeaponChanged;
    public static Projectile CurrentProjectile { get; private set; }
    private bool isAttacking;
    public static event Action<bool> IsPlayerAttacking;
    [SerializeField] private MonoBehaviour playerMovementScript;
    [Header("Melee Attack")]
    [SerializeField] private Transform meleeAttackPoint;
    [SerializeField] private LayerMask enemyLayer;
    [Header("Inventory Drop")]
    [SerializeField] private Transform dropPoint;

    public static Transform PlayerTransform { get; private set; }

    [Header("Keyboard Auto-Aim")]
    [SerializeField] private float autoAimRange = 20f;
    [SerializeField] private float autoAimAngle = 35f;

    private void Awake()
    {
        PlayerTransform = transform;
        attackAction = InputSystem.actions.FindAction("Player/Attack");
        attackAnimator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        attackAction?.Enable();
        PlayerItem.OnItemCollected += OnWeaponCollected;
    }

    private void OnDisable()
    {
        attackAction?.Disable();
        PlayerItem.OnItemCollected -= OnWeaponCollected;
    }

    private void Update()
    {
        if (isAttacking) return;

        if (Keyboard.current.qKey.wasPressedThisFrame) CycleWeapon();
        if (Keyboard.current != null &&  Keyboard.current.gKey.wasPressedThisFrame)
        {
            DropCurrentWeapon();
            Debug.Log("WeaponSpawned");
        }
        if (Keyboard.current.fKey.wasPressedThisFrame) Attack();
    }

    public static Vector3 GetPlayerShootDirection(Vector3 muzzlePosition, float range = 20f, float maxAngle = 35f)
    {
        if (PlayerTransform == null) return Vector3.forward;

        Vector3 flatForward = PlayerTransform.forward;
        flatForward.y = 0f;
        flatForward.Normalize();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform bestTarget = null;
        float closestDist = range;

        foreach (GameObject enemy in enemies)
        {
            if (!enemy.activeInHierarchy) continue;

            Vector3 toEnemy = enemy.transform.position - PlayerTransform.position;
            Vector3 flatToEnemy = new Vector3(toEnemy.x, 0f, toEnemy.z);
            float dist = flatToEnemy.magnitude;

            if (dist <= closestDist && Vector3.Angle(flatForward, flatToEnemy) <= maxAngle)
            {
                closestDist = dist;
                bestTarget = enemy.transform;
            }
        }

        if (bestTarget != null)
        {
            Vector3 targetPoint = bestTarget.position + Vector3.up * 1.0f;
            return (targetPoint - muzzlePosition).normalized;
        }

        return flatForward;
    }

    private void OnWeaponCollected(WeaponData collectedWeapon)
    {
        if (collectedWeapon == null) return;

        int existingIndex = collectedInventory.FindIndex(x => x.weaponName == collectedWeapon.weaponName);
        if (existingIndex != -1)
        {
            if (collectedWeapon.grenadePrefab != null)
            {
                var existing = collectedInventory[existingIndex];
                existing.grenadeCount++;
                collectedInventory[existingIndex] = existing;
            }
            return;
        }

        int index = totalWeaponList.FindIndex(x => x.weaponName == collectedWeapon.weaponName);
        if (index == -1) return;

        WeaponSlot slot = totalWeaponList[index];
        slot.weaponData = collectedWeapon;
        if (collectedWeapon.grenadePrefab != null) slot.grenadeCount = 1;

        if (slot.weaponButton != null && uiButtonParent != null)
        {
            Button btnObj = Instantiate(slot.weaponButton, uiButtonParent);
            slot.weaponButton = btnObj;
            string nameToEquip = slot.weaponName;
            btnObj.onClick.AddListener(() => DropWeaponByIndex(collectedInventory.FindIndex(x => x.weaponName == nameToEquip)));
        }

        if (slot.weaponInHand != null) slot.weaponInHand.SetActive(false);
        collectedInventory.Add(slot);
        if (collectedInventory.Count == 1) EquipWeaponByIndex(0);
    }
    public void DropWeaponByIndex(int index, bool spawnPickup = true)
    {
        if (index < 0 || index >= collectedInventory.Count)
            return;

        WeaponSlot slot = collectedInventory[index];

        if (slot.weaponInHand != null)
            slot.weaponInHand.SetActive(false);

        if (slot.weaponButton != null)
            Destroy(slot.weaponButton.gameObject);

        if (spawnPickup)
        {
            if (slot.pickupPrefab == null || dropPoint == null)
            {
                Debug.LogError("Pickup Prefab or Drop Point is missing!");
                return;
            }

            GameObject droppedItem = Instantiate(slot.pickupPrefab, dropPoint.position, dropPoint.rotation);
            if (droppedItem.TryGetComponent(out PlayerItem item))
                item.SetWeaponData(slot.weaponData);
        }

        collectedInventory.RemoveAt(index);

        if (collectedInventory.Count > 0)
        {
            EquipWeaponByIndex(Mathf.Min(index, collectedInventory.Count - 1));
        }
        else
        {
            currentInventoryIndex = -1;
            CurrentProjectile = null;
            CurrentMuzzlePoint = null;
            attackAnimator?.SetInteger("WeaponType", 0);
            OnWeaponChanged?.Invoke("None");
        }
    }

    public void DropCurrentWeapon()
    {
        DropWeaponByIndex(currentInventoryIndex);
    }

    public void PerformPlayerMeleeAttack()
    {
        Debug.Log("PLAYER MELEE ATTACK EVENT TRIGGERED!");

        if (currentInventoryIndex < 0)
        {
            Debug.LogError("No weapon equipped!");
            return;
        }

        WeaponSlot activeSlot = collectedInventory[currentInventoryIndex];
        if (activeSlot.slashVFX != null && activeSlot.muzzlePoint != null)
        {
            Debug.Log("sword slash");
            VisualEffect spawnedSlash = Instantiate(
                activeSlot.slashVFX,
                activeSlot.muzzlePoint.position,
                activeSlot.muzzlePoint.rotation
            );
            spawnedSlash.gameObject.SetActive(true);
            spawnedSlash.Play();

            Destroy(spawnedSlash.gameObject, 2f);
        }

        if (meleeAttackPoint == null)
        {
            Debug.LogError("MeleeAttackPoint is not assigned!");
            return;
        }

        WeaponData weapon = collectedInventory[currentInventoryIndex].weaponData;

        if (weapon == null)
        {
            Debug.LogError("WeaponData is missing!");
            return;
        }

        Collider[] hits = Physics.OverlapSphere(
            meleeAttackPoint.position,
            weapon.meleeRadius
        );

        Debug.Log("Detected colliders: " + hits.Length);
        foreach (Collider hit in hits)
        {
            if (hit.gameObject == hit.transform.root.gameObject)
            {
                Enemy enemy = hit.GetComponent<Enemy>();

                if (enemy != null)
                {
                    enemy.Damage(weapon.meleeDamage);
                }
            }
        }
    }

    private void CycleWeapon()
    {
        if (collectedInventory.Count == 0) return;
        currentInventoryIndex = (currentInventoryIndex + 1) % collectedInventory.Count;
        EquipWeaponByIndex(currentInventoryIndex);
    }

    private void EquipWeaponByIndex(int index)
    {
        if (index < 0 || index >= collectedInventory.Count) return;

        currentInventoryIndex = index;
        WeaponSlot activeSlot = collectedInventory[currentInventoryIndex];

        CurrentProjectile = activeSlot.weaponData != null ? activeSlot.weaponData.projectileData : null;
        CurrentMuzzlePoint = activeSlot.muzzlePoint;

        attackAnimator?.SetInteger("WeaponType", activeSlot.animatorWeaponTypeID);

        foreach (WeaponSlot slot in totalWeaponList)
        {
            if (slot.weaponInHand != null)
                slot.weaponInHand.SetActive(slot.weaponName == activeSlot.weaponName);
        }

        OnWeaponChanged?.Invoke(activeSlot.weaponName);
    }


    public void PerformPlayerGrenadeThrow()
    {
        if (currentInventoryIndex < 0) return;

        var activeSlot = collectedInventory[currentInventoryIndex];
        var weapon = activeSlot.weaponData;
        if (weapon == null || weapon.grenadePrefab == null || activeSlot.grenadeCount <= 0) return;

        activeSlot.grenadeCount--;
        collectedInventory[currentInventoryIndex] = activeSlot;

        Transform spawnPoint = activeSlot.muzzlePoint != null ? activeSlot.muzzlePoint : transform;
        GameObject grenadeObj = Instantiate(weapon.grenadePrefab, spawnPoint.position, spawnPoint.rotation);

        if (grenadeObj.TryGetComponent(out Grenade grenade)) grenade.SetWeaponData(weapon);
        if (grenadeObj.TryGetComponent(out Rigidbody rb)) rb.AddForce(transform.forward * weapon.throwForce, ForceMode.VelocityChange);
        if (activeSlot.weaponInHand != null) activeSlot.weaponInHand.SetActive(false);
    }
    private void Attack()
    {
        if (currentInventoryIndex < 0) return;

        var activeSlot = collectedInventory[currentInventoryIndex];
        if (activeSlot.weaponData.grenadePrefab != null && activeSlot.grenadeCount <= 0) return;

        if (attackAnimator != null)
        {
            IsAttacking = true;
            if (playerMovementScript != null) playerMovementScript.enabled = false;
            OnAttackStateChanged?.Invoke(true);
            attackAnimator.SetTrigger("Attack");
        }
    }

    public bool IsAttacking
    {
        get => isAttacking;
        set
        {
            if (isAttacking == value) return;

            isAttacking = value;
            IsPlayerAttacking?.Invoke(isAttacking);
        }
    }
    public void PlayerAttacking()
    {
        IsAttacking = !IsAttacking;
    }
    public void EndAttack()
    {
        IsAttacking = false;
        if (playerMovementScript != null) playerMovementScript.enabled = true;
        OnAttackStateChanged?.Invoke(false);

        if (currentInventoryIndex < 0) return;

        var activeSlot = collectedInventory[currentInventoryIndex];
        if (activeSlot.weaponData.grenadePrefab != null)
        {
            if (activeSlot.grenadeCount > 0 && activeSlot.weaponInHand != null)
                activeSlot.weaponInHand.SetActive(true);
            else if (activeSlot.grenadeCount <= 0)
                DropWeaponByIndex(currentInventoryIndex, false); 
        }
    }
    }
