using System.Collections.Generic;
using UnityEngine;

public class ShootingSword : MonoBehaviour
{

    [SerializeField]
    private Vector3 directionVector;
    
    [SerializeField]
    private List<FlashProjectile> flashProjectileList;

    private void OnEnable()
    {
        int disabledProjectile = 0;
        for (int i=0; i< flashProjectileList.Count; i++)
            if (!flashProjectileList[i].gameObject.activeSelf)
            {
                disabledProjectile = i;
                break;
            }
        flashProjectileList[disabledProjectile].gameObject.SetActive(true);
        flashProjectileList[disabledProjectile].Init(transform.parent.gameObject, directionVector, 100f, transform.position);
        flashProjectileList[disabledProjectile].SetAnimationDirection(directionVector);
    }

}