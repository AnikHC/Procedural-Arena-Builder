using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
[System.Serializable]
public class DungeonDatas
{
    public List<Vector2Int> floorPositions;
    public List<Vector2Int> wallsInBetween;
    public List<Vector2Int> straightUpDown_Left;
    public List<Vector2Int>straightUpDown_Right;
    public List<Vector2Int> straightLeftRight_Up;
    public List<Vector2Int> straightLeftRight_Down;
    public List<Vector2Int> downRightCorner;
    public List<Vector2Int> downLeftCorner;
    public List<Vector2Int> upRightCorner;
    public List<Vector2Int> upLeftCorner;
    public List<Vector2Int> bentLeft;
    public List<Vector2Int> bentRight;
}
public class LoadSavedDungeonData : MonoBehaviour
{
    DungeonDatas dungeonDatas = new();

    #region FloorGeneration
    [Header("Game Object Refferences.")]
    [SerializeField] private Tilemap floorTileMap;
    [SerializeField] private Tilemap wallTileMap;

    [Header("Saved File Refference")]
    [SerializeField] public TextAsset savedDungeonFile;

    [Header("Tile Refferences")]
    public Sprite floorTileSprite;
    public Sprite wallsInBetweenSprite;
    public Sprite straightUpDown_LeftSprite;
    public Sprite straightUpDown_RightSprite;
    public Sprite straightLeftRight_UpSprite;
    public Sprite straightLeftRight_DownSprite; 
    public Sprite downRightCornerSprite;
    public Sprite downLeftCornerSprite;
    public Sprite upRightCornerSprite;
    public Sprite upLeftCornerSprite;
    public Sprite bentLeftSprite;
    public Sprite bentRightSprite;

    private TileBase floorTile;
    private TileBase wallsInBetween;
    private TileBase straightUpDown_Left;
    private TileBase straightUpDown_Right;
    private TileBase straightLeftRight_Up;
    private TileBase straightLeftRight_Down; 
    private TileBase downRightCorner;
    private TileBase downLeftCorner;
    private TileBase upRightCorner;
    private TileBase upLeftCorner;
    private TileBase bentLeft;
    private TileBase bentRight;
    public void GenerateFloorTiles(IEnumerable <Vector2Int> floorPositions)
    {
        PaintTiles(floorPositions,floorTileMap,floorTile);
    }

    private void PaintTiles(IEnumerable<Vector2Int> positions, Tilemap tileMap, TileBase tile)
    {
        foreach (var position in positions)
        {
            PaintSingleTile(position,tileMap,tile);
        }
    }

    private void PaintSingleTile(Vector2Int position, Tilemap tileMap, TileBase tile)
    {
        var tilePosition = tileMap.WorldToCell((Vector3Int)position);
        tileMap.SetTile(tilePosition,tile);
    }
    public void PaintWallTile(List<Vector2Int> wallPosition, TileBase wallTile)
    {
        PaintTiles(wallPosition,wallTileMap,wallTile);
    }
    #endregion

    public void LoadData()
    {
        //string json = File.ReadAllText(savedFileLocation);

        floorTileMap.ClearAllTiles();
        wallTileMap.ClearAllTiles();

        dungeonDatas = JsonUtility.FromJson<DungeonDatas>(savedDungeonFile.text);
        Debug.Log(dungeonDatas.floorPositions.Count+" "+dungeonDatas.straightUpDown_Left.Count+" "+dungeonDatas.wallsInBetween.Count+" "+
            dungeonDatas.straightUpDown_Right.Count+" "+dungeonDatas.straightLeftRight_Up.Count+" "+
            dungeonDatas.straightLeftRight_Down.Count+" "+dungeonDatas.downLeftCorner.Count+" "+dungeonDatas.downRightCorner.Count+" "+
            dungeonDatas.bentLeft.Count+" "+dungeonDatas.bentRight.Count);   

        PNGToTileBase();

        GenerateFloorTiles(dungeonDatas.floorPositions);
        PaintWallTile(dungeonDatas.wallsInBetween,wallsInBetween);
        PaintWallTile(dungeonDatas.straightUpDown_Left,straightUpDown_Left);
        PaintWallTile(dungeonDatas.straightUpDown_Right,straightUpDown_Right);
        PaintWallTile(dungeonDatas.straightLeftRight_Up,straightLeftRight_Up);
        PaintWallTile(dungeonDatas.straightLeftRight_Down,straightLeftRight_Down);
        PaintWallTile(dungeonDatas.downLeftCorner,downLeftCorner);
        PaintWallTile(dungeonDatas.downRightCorner,downRightCorner);
        PaintWallTile(dungeonDatas.upLeftCorner,upLeftCorner);
        PaintWallTile(dungeonDatas.upRightCorner,upRightCorner);
        PaintWallTile(dungeonDatas.bentLeft,bentLeft);
        PaintWallTile(dungeonDatas.bentRight,bentRight);
    }

    public void PNGToTileBase()
    {
        floorTile = TileBaseCreation(floorTileSprite);    
        wallsInBetween = TileBaseCreation(wallsInBetweenSprite);          
        straightUpDown_Left = TileBaseCreation(straightUpDown_LeftSprite);      
        straightUpDown_Right = TileBaseCreation(straightUpDown_RightSprite);     
        straightLeftRight_Up = TileBaseCreation(straightLeftRight_UpSprite);     
        straightLeftRight_Down = TileBaseCreation(straightLeftRight_DownSprite);    
        downRightCorner = TileBaseCreation(downRightCornerSprite);          
        downLeftCorner = TileBaseCreation(downLeftCornerSprite);           
        upRightCorner = TileBaseCreation(upRightCornerSprite);            
        upLeftCorner = TileBaseCreation(upLeftCornerSprite);            
        bentLeft = TileBaseCreation(bentLeftSprite);                 
        bentRight = TileBaseCreation(bentRightSprite);      
    }
    public TileBase TileBaseCreation(Sprite sprite)
    {
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;

        return tile;
    }   

}         