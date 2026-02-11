using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Tilemaps;
using Debug = UnityEngine.Debug;

[Serializable]
public class MapManager: MonoBehaviour
{
    public static MapManager Instance;

    [SerializeField]
    private Vector2Int screenSize = new Vector2Int(100, 50);

    [SerializeField]
    private int levelWidth = 100, levelHeight = 100;

    private int currentLevelX, currentLevelY;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private Vector3 TransferredPosition(Vector3 exit, Vector2 direction)
    {
        int newX = (int)exit.x;
        int newY = (int)exit.y;
        if (direction.x > 0)
            newX = 0;
        if (direction.x < 0)
            newX = levelWidth;
        if (direction.y > 0)
            newY = 0;
        if (direction.y < 0)
            newY = levelHeight;
        return new Vector3(newX, newY);
    }

    public void TransferToOtherLevelEntrance(Vector2 direction, GameObject someObject)
    {
        if (direction.x + currentLevelX > -1 && direction.x + currentLevelX < levelWidth &&
            currentLevelY - direction.y > -1 && currentLevelY - direction.y < levelHeight)
        {
            someObject.transform.position = TransferredPosition(someObject.transform.position, direction);
            var body = someObject.GetComponent<Rigidbody2D>();
            if(body != null)
                body.linearVelocity = Vector2.zero;
            //todo: if not player, delete object and add it in list of objects in other level;
        }
    }
}
