using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public class TileBaseData
{
    public TileBase floorTile;
    public TileBase UpDown_Left;
    public TileBase UpDown_Right;
    public TileBase LeftRight_Up;
    public TileBase LeftRight_Down;
    public TileBase downRightCorner;
    public TileBase downLeftCorner;
    public TileBase upRightCorner;
    public TileBase upLeftCorner;
    public TileBase bentLeftCorner;
    public TileBase bentRightCorner;
    public TileBase middleWall;
    
}

public class ScenePersistentScript : MonoBehaviour
{
    public static ScenePersistentScript instance;
    public TileBaseData tileBaseData;
    public Color bGColor;
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        Debug.Log("Awake");
        DontDestroyOnLoad(this);
    }
}
