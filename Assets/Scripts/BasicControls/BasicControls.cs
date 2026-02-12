using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class BasicMovement : MonoBehaviour
{
    [SerializeField]
    protected AnimatorController animator;
    
    [SerializeField]
    private StatsController stats;
    
    [SerializeField]
    private Health health;

    [SerializeField]
    protected Movement movement;

    [SerializeField]
    protected Jumping jumping;

    [SerializeField]
    private Weapon weapon;

    [SerializeField]
    protected Inventory inventory;
    
    private bool attacking;

    private List<Item> pickableItems = new List<Item>();

    private void Awake()
    {
        Awaking();
    }

    private void Update()
    {
        Updating();
    }

    protected virtual void Awaking()
    {
        inventory.InitInventory();
    }

    protected virtual void Updating()
    {
    }

    ///////MOVE///////
    public void HandleMoveCommand(Vector2 direction)
    {
        SetMovingAnimation(direction);
        if (!attacking)
            movement.Move(direction);
    }

    private void SetMovingAnimation(Vector2 direction)
    {
        if (animator == null) return;
        bool isXGreater = Math.Abs(direction.x) > Math.Abs(direction.y);
        if(direction.x != 0 || direction.y != 0)
        {
            animator.SetBool("Up", direction.y > 0 && !isXGreater);
            animator.SetBool("Down", direction.y < 0 && !isXGreater);
            animator.SetBool("Right", direction.x > 0 && isXGreater);
            animator.SetBool("Left", direction.x < 0 && isXGreater);
        }
        animator.SetBool("Move", (direction.x != 0 || direction.y != 0) && !attacking);
    }
    public void HandleJumpStartCommand()
    {
        jumping.StartJumping();
    }
    
    public void HandleJumpCommand()
    {
        jumping.JumpIfPossible();
    }
    
    public void HandleJumpEndCommand(InputAction.CallbackContext context)
    {
        jumping.EndJumping();
    }

    ///////PICKING UP///////

    public void IncludePickable(Item newP)
    {
        pickableItems.Add(newP);
    }

    public void ExcludePickable(Item ExcP)
    {
        if (pickableItems.Contains(ExcP))
            pickableItems.Remove(ExcP);
    }

    public bool PickUp(Item specifiedItem = null)
    {
        ClearEmptyItems();
        if (pickableItems.Count == 0)
            return false;
        int itemIndex = ChooseItemIndex(specifiedItem);
        if (itemIndex == -1) return false;
        if (!inventory.TryToAddItem(pickableItems[itemIndex].GetComponent<Item>()))
            return false;
        Destroy(pickableItems[itemIndex].gameObject);
        return true;
    }

    private void ClearEmptyItems()
    {
        //absolutely needed: without it item[0] will sometimes be null after picking up previous item, and won't be deleted for some reason
        //if you simply put item.RemoveAt(0) after deletion of item, however, two items will be removed from List! magic
        while (pickableItems[0] == null)
            pickableItems.RemoveAt(0);
    }

    private int ChooseItemIndex(Item specifiedItem)
    {
        if (specifiedItem != null)
        {
            for (int i = 0; i < pickableItems.Count; i++)
                if (specifiedItem.Index == pickableItems[i].Index)
                    return i;
        }
        else
            return 0;
        return -1;
    }

    ///////ACTIONS AND ATTACKS///////

    protected void Attack(bool attack)
    {
        if (weapon == null)
        {
            Debug.Log("GameObject with damaging collider (representation of fist, weapon, etc.) is missing.");
            return;
        }
        attacking = attack;
        weapon.Damage = stats.Damage;
        if(animator != null)
            animator.SetBool("Attack", attacking);
    }
    
    protected void StrongAttack(bool attack)
    {
        if (weapon == null)
        {
            Debug.Log("GameObject with damaging collider (representation of fist, weapon, etc.) is missing.");
            return;
        }
        attacking = attack;
        weapon.Damage = stats.StrongAttackDamage;
        if(animator != null)
            animator.SetBool("StrongAttack", attacking);
    }

    ///////HEALTH///////

    public bool IsAlive => health.HP > 0;

    ///////SAVE&LOAD///////
/*
    public void BasicLoadData(SaveData saveData)
    {
        transform.position = saveData.position.ToV3();
        transform.eulerAngles = saveData.rotation.ToV3();
        //thisObject.velocity = saveData.velocity.ToV3();
        health.LoadValues(saveData.damage, saveData.defense, saveData.health);
        if (transform.eulerAngles.y != 0)
        {
            //facingRight = false;
        }
    }*/
}
