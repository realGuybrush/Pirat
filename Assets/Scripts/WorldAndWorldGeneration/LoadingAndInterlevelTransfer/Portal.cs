using UnityEngine;

public class Portal: MonoBehaviour
{
    [SerializeField]
    private Vector2Int direction;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<BasicMovement>() != null)
        {
            MapManager.Instance.TransferToOtherLevelEntrance(direction, other.gameObject);
            if (other.gameObject.tag == "Player")
            {
                //MapManager.Instance.LoadLevel(direction);
            }
        }
    }
}
