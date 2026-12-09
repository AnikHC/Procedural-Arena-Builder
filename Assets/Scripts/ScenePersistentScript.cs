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
    public TileBaseData(TileBaseData data)
    {
        floorTile = data.floorTile;
        UpDown_Left = data.UpDown_Left;
        UpDown_Right = data.UpDown_Right;
        LeftRight_Up = data.LeftRight_Up;
        LeftRight_Down = data.LeftRight_Down;
        downRightCorner = data.downRightCorner;
        downLeftCorner = data.downLeftCorner;
        upRightCorner = data.upRightCorner;
        upLeftCorner = data.upLeftCorner;
        bentLeftCorner = data.bentLeftCorner;
        bentRightCorner = data.bentRightCorner;
        middleWall = data.middleWall;
    }
    
}

public class ScenePersistentScript : MonoBehaviour
{
    public static ScenePersistentScript instance;
    public TileTextureData tileTextureData;
    public TileBaseData tileBaseData;
    public TileBaseData tileBaseDataSaved;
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
