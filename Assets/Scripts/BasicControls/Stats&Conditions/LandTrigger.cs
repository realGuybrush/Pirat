using UnityEngine;

public class LandTrigger : MonoBehaviour
{
    private bool airborne = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        airborne = false;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        airborne = true;
    }

    public bool IsAirborne => airborne;
}