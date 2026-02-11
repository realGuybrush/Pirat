using System;
using UnityEngine;

[Serializable]
public class Item : MonoBehaviour
{
    private PlayerControls player;

    [SerializeField]
    private ItemType type;

    [SerializeField]
    private int itemIndex; //must be equal to index in WorldManager.GiantItemList

    [SerializeField]
    private int maxStack;

    [SerializeField]
    private int amount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        player = collision.gameObject.GetComponent<PlayerControls>();
        if (player != null)
        {
            player.IncludePickable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        player = collision.gameObject.GetComponent<PlayerControls>();
        if (player != null)
        {
            player.ExcludePickable(this);
        }
    }

    public int Index => itemIndex;
    public ItemType itemType => type;
    public int MaxStack => maxStack;

    public int Amount
    {
        get => amount;
        set => amount = value;
    }
}
