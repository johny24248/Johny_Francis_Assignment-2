using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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

        [HideInInspector] public WeaponData weaponData;
    }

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
    private bool isAttacking = false;
    [SerializeField] private MonoBehaviour playerMovementScript;
    [Header("Melee Attack")]
    [SerializeField] private Transform meleeAttackPoint;
    [SerializeField] private LayerMask enemyLayer;
    [Header("Inventory Drop")]
    [SerializeField] private Transform dropPoint;

    private void Awake()
    {
        attackAction = InputSystem.actions.FindAction("Player/Attack");
        attackAnimator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;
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
        if (attackAction != null && attackAction.WasPressedThisFrame()) Attack();
    }


    private void OnWeaponCollected(WeaponData collectedWeapon)
    {
        if (collectedWeapon == null ||
            collectedInventory.Exists(x => x.weaponName == collectedWeapon.weaponName))
            return;

        int index = totalWeaponList.FindIndex(
            x => x.weaponName == collectedWeapon.weaponName
        );

        if (index == -1) return;

        WeaponSlot slot = totalWeaponList[index];
        slot.weaponData = collectedWeapon;

        if (slot.weaponButton != null && uiButtonParent != null)
        {
            Button btnObj = Instantiate(slot.weaponButton, uiButtonParent);
            slot.weaponButton = btnObj;

            string nameToEquip = slot.weaponName;

            btnObj.onClick.AddListener(() =>
            {
                int weaponIndex = collectedInventory.FindIndex(
                    x => x.weaponName == nameToEquip
                );

                DropWeaponByIndex(weaponIndex);
            });
        }

        if (slot.weaponInHand != null)
            slot.weaponInHand.SetActive(false);

        collectedInventory.Add(slot);

        if (collectedInventory.Count == 1)
            EquipWeaponByIndex(0);
    }


    public void DropWeaponByIndex(int index)
    {
        if (index < 0 || index >= collectedInventory.Count)
            return;

        WeaponSlot slot = collectedInventory[index];


        if (slot.pickupPrefab == null)
        {
            Debug.LogError(slot.weaponName + " Pickup Prefab is missing!");
            return;
        }

        if (dropPoint == null)
        {
            Debug.LogError("Drop Point is missing!");
            return;
        }

        Debug.Log("Pickup Prefab: " + slot.pickupPrefab.name);
        Debug.Log("Drop Point: " + dropPoint.name);

        // Hide the existing weapon in player's hand
        if (slot.weaponInHand != null)
            slot.weaponInHand.SetActive(false);

        // Remove the inventory button
        if (slot.weaponButton != null)
            Destroy(slot.weaponButton.gameObject);

        // Spawn pickup at the drop point
        GameObject droppedItem = Instantiate(
            slot.pickupPrefab,
            dropPoint.position,
            dropPoint.rotation
        );

        PlayerItem item = droppedItem.GetComponent<PlayerItem>();

        if (item != null)
            item.SetWeaponData(slot.weaponData);

        // Remove weapon from inventory
        collectedInventory.RemoveAt(index);

        // Update equipped weapon
        if (collectedInventory.Count > 0)
        {
            int nextIndex = Mathf.Min(index, collectedInventory.Count - 1);
            EquipWeaponByIndex(nextIndex);
        }
        else
        {
            currentInventoryIndex = -1;
            CurrentProjectile = null;
            attackAnimator?.SetInteger("WeaponType", 0);
            OnWeaponChanged?.Invoke("None");
        }
    }
    public void DropCurrentWeapon()
    {
        DropWeaponByIndex(currentInventoryIndex);
    }
    //public void DropCurrentWeapon()
    //{
    //    if (currentInventoryIndex < 0 ||
    //        currentInventoryIndex >= collectedInventory.Count)
    //        return;

    //    WeaponSlot slot = collectedInventory[currentInventoryIndex];

    //    if (slot.weaponData == null)
    //        return;

    //    if (slot.pickupPrefab == null || dropPoint == null)
    //    {
    //        Debug.LogWarning("Pickup Prefab or Drop Point is missing!");
    //        return;
    //    }

    //    // Hide existing weapon in hand
    //    if (slot.weaponInHand != null)
    //        slot.weaponInHand.SetActive(false);

    //    // Remove inventory button
    //    if (slot.weaponButton != null)
    //        Destroy(slot.weaponButton.gameObject);

    //    // Spawn world pickup
    //    GameObject droppedItem = Instantiate(
    //        slot.pickupPrefab,
    //        dropPoint.position,
    //        dropPoint.rotation
    //    );

    //    DropWeaponByIndex(currentInventoryIndex);

    //    PlayerItem item = droppedItem.GetComponent<PlayerItem>();

    //    if (item != null)
    //        item.SetWeaponData(slot.weaponData);

    //    // Remove from inventory
    //    collectedInventory.RemoveAt(currentInventoryIndex);

    //    currentInventoryIndex = -1;
    //    CurrentProjectile = null;

    //    if (collectedInventory.Count > 0)
    //    {
    //        EquipWeaponByIndex(0);
    //    }
    //    else
    //    {
    //        attackAnimator?.SetInteger("WeaponType", 0);
    //        OnWeaponChanged?.Invoke("None");
    //    }
    //}


    public void PerformPlayerMeleeAttack()
    {
        Debug.Log("PLAYER MELEE ATTACK EVENT TRIGGERED!");

        if (meleeAttackPoint == null)
        {
            Debug.LogError("MeleeAttackPoint is not assigned!");
            return;
        }

        if (currentInventoryIndex < 0)
        {
            Debug.LogError("No weapon equipped!");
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

        attackAnimator?.SetInteger("WeaponType", activeSlot.animatorWeaponTypeID);

        foreach (WeaponSlot slot in totalWeaponList)
        {
            if (slot.weaponInHand != null)
                slot.weaponInHand.SetActive(slot.weaponName == activeSlot.weaponName);
        }

        OnWeaponChanged?.Invoke(activeSlot.weaponName);
    }

    private void Attack()
    {
        if (attackAnimator != null)
        {
            isAttacking = true;
            if (playerMovementScript != null) playerMovementScript.enabled = false;
            OnAttackStateChanged?.Invoke(true);
            attackAnimator.SetTrigger("Attack");
        }
    }
    public void EndAttack()
    {
        Debug.Log("END ATTACK CALLED!");
        isAttacking = false;
        if (playerMovementScript != null) playerMovementScript.enabled = true;
        OnAttackStateChanged?.Invoke(false);
    }
}
