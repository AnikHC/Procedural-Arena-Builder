using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using SimpleFileBrowser;
using System;
using Vector3 = UnityEngine.Vector3;
using Vector2 = UnityEngine.Vector2;
using System.Threading.Tasks;

[Serializable]
public class TilesClass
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
public class TileChangeScript : MonoBehaviour
{
    [Header("Tile Location")]
    public Vector2Int[] floorTile;
    public Vector2Int[] UpDown_Left;
    public Vector2Int[] UpDown_Right;
    public Vector2Int[] LeftRight_Up;
    public Vector2Int LeftRight_Down;
    public Vector2Int[] downRightCorner;
    public Vector2Int[] downLeftCorner;
    public Vector2Int upRightCorner;
    public Vector2Int upLeftCorner;
    public Vector2Int bentLeftCorner;
    public Vector2Int bentRightCorner;
    public Vector2Int middleWall;

    [Header("Refferences")]
    [SerializeField] private new Camera camera;
    [SerializeField] private Tilemap placedTilemap;
    [SerializeField] private Tilemap guideTilemap;

    [Header("Variables")]
    [SerializeField] private float pixelsPerUnit;
    [SerializeField] public TilesClass guideTiles;
    private TileBaseData previewTiles;

    private void Awake()
    {
        previewTiles = ScenePersistentScript.instance.tileBaseData;
        camera.backgroundColor = ScenePersistentScript.instance.bGColor;
        PlaceGuideTiles();
        PlacePreviewTile();
    }
    private void Update()
    {
        // Add !FileBrowser.IsOpen so clicks inside the file browser don't trigger PlaceTile() again
        if (!FileBrowser.IsOpen && Input.GetKeyDown(KeyCode.Mouse0)) 
        {
            _ = PlaceTile(); // Using '_ =' silences the compiler warning for calling an async Task in Update
        }
    }

    private async Task PlaceTile()
    {
        Vector3 mousePosition = camera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        Vector3Int tilePosition = placedTilemap.WorldToCell(mousePosition);
        if ((Vector2Int)tilePosition == LeftRight_Down)
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.LeftRight_Down = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == bentLeftCorner)
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.bentLeftCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == bentRightCorner)
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.bentRightCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == upLeftCorner)
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.upLeftCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == upRightCorner)
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.upRightCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == middleWall)
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.middleWall = selectedTileBase;
        }
        else if (downRightCorner.Contains((Vector2Int)tilePosition))
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(downRightCorner.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.downRightCorner = selectedTileBase;
        }
        else if (downLeftCorner.Contains((Vector2Int)tilePosition))
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(downLeftCorner.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.downLeftCorner = selectedTileBase;
        }
        else if (LeftRight_Up.Contains((Vector2Int)tilePosition))
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(LeftRight_Up.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.LeftRight_Up = selectedTileBase;
        }
        else if (UpDown_Right.Contains((Vector2Int)tilePosition))
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(UpDown_Right.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.UpDown_Right = selectedTileBase;
        }
        else if (UpDown_Left.Contains((Vector2Int)tilePosition))
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(UpDown_Left.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.UpDown_Left = selectedTileBase;
        }
        else if (floorTile.Contains((Vector2Int)tilePosition))
        {
            TileBase selectedTileBase = await WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(floorTile.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.floorTile = selectedTileBase;
        }
        else
        {
            return;
        }
    }
    public TileBase CreateTileFromPng(string filePath)
    {
        if (!File.Exists(filePath)) return null;

        byte[] fileData = File.ReadAllBytes(filePath);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(fileData);
        texture.filterMode = FilterMode.Point;

        Rect rect = new Rect(0, 0, texture.width, texture.height);
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        Sprite sprite = Sprite.Create(texture, rect, pivot, pixelsPerUnit);

        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;

        return tile;
    }

    public async Task<TileBase> WriteTileData(Vector3Int tilePosition)
    {
        FileBrowser.SetFilters(false, new FileBrowser.Filter("PNG Images", ".png"));

        // Create a bridge that waits for SimpleFileBrowser's UI callback
        var tcs = new TaskCompletionSource<string>();

        FileBrowser.ShowLoadDialog(
            onSuccess: (string[] paths) => tcs.SetResult(paths[0]),
            onCancel: () => tcs.SetResult(null),
            pickMode: FileBrowser.PickMode.Files,
            allowMultiSelection: false,
            title: "Select PNG"
        );

        // Execution pauses right here until the user picks a file or cancels
        string selectedFilePath = await tcs.Task;

        if (string.IsNullOrEmpty(selectedFilePath)) return null;

        TileBase selectedTileBase = CreateTileFromPng(selectedFilePath);
        placedTilemap.SetTile(tilePosition, selectedTileBase);
        guideTilemap.SetTile(tilePosition, null);

        // Returns the TileBase just like your original code!
        return selectedTileBase;
    }

    private void PlaceRemainingTiles(List<Vector2Int> positions, TileBase tile)
    {
        foreach (var position in positions)
        {
            placedTilemap.SetTile((Vector3Int)position,tile);
            guideTilemap.SetTile((Vector3Int)position,null);
        }
    }
    private void PlaceGuideTiles()
    {
        foreach (var position in floorTile)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            guideTilemap.SetTile(tilePosition,guideTiles.floorTile);
        }

        foreach (var position in UpDown_Left)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            guideTilemap.SetTile(tilePosition,guideTiles.UpDown_Left);
        }

        foreach (var position in UpDown_Right)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            guideTilemap.SetTile(tilePosition,guideTiles.UpDown_Right);
        }

        foreach (var position in LeftRight_Up)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            guideTilemap.SetTile(tilePosition,guideTiles.LeftRight_Up);
        }

        foreach (var position in downRightCorner)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            guideTilemap.SetTile(tilePosition,guideTiles.downRightCorner);
        }

        foreach (var position in downLeftCorner)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            guideTilemap.SetTile(tilePosition,guideTiles.downLeftCorner);
        }

        Vector3Int tilePosition1 = new(LeftRight_Down.x,LeftRight_Down.y,0);
        guideTilemap.SetTile(tilePosition1,guideTiles.LeftRight_Down);

        tilePosition1 = new(upRightCorner.x,upRightCorner.y,0);
        guideTilemap.SetTile(tilePosition1,guideTiles.upRightCorner);

        tilePosition1 = new(upLeftCorner.x,upLeftCorner.y,0);
        guideTilemap.SetTile(tilePosition1,guideTiles.upLeftCorner);

        tilePosition1 = new(bentLeftCorner.x,bentLeftCorner.y,0);
        guideTilemap.SetTile(tilePosition1,guideTiles.bentLeftCorner);

        tilePosition1 = new(bentRightCorner.x,bentRightCorner.y,0);
        guideTilemap.SetTile(tilePosition1,guideTiles.bentRightCorner);

        tilePosition1 = new(middleWall.x,middleWall.y,0);
        guideTilemap.SetTile(tilePosition1,guideTiles.middleWall);
    }
    private void PlacePreviewTile()
    {
        foreach (var position in floorTile)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            placedTilemap.SetTile(tilePosition,previewTiles.floorTile);
        }

        foreach (var position in UpDown_Left)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            placedTilemap.SetTile(tilePosition,previewTiles.UpDown_Left);
        }

        foreach (var position in UpDown_Right)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            placedTilemap.SetTile(tilePosition,previewTiles.UpDown_Right);
        }

        foreach (var position in LeftRight_Up)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            placedTilemap.SetTile(tilePosition,previewTiles.LeftRight_Up);
        }

        foreach (var position in downRightCorner)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            placedTilemap.SetTile(tilePosition,previewTiles.downRightCorner);
        }

        foreach (var position in downLeftCorner)
        {
            Vector3Int tilePosition = new(position.x,position.y,0);
            placedTilemap.SetTile(tilePosition,previewTiles.downLeftCorner);
        }

        Vector3Int tilePosition1 = new(LeftRight_Down.x,LeftRight_Down.y,0);
        placedTilemap.SetTile(tilePosition1,previewTiles.LeftRight_Down);

        tilePosition1 = new(upRightCorner.x,upRightCorner.y,0);
        placedTilemap.SetTile(tilePosition1,previewTiles.upRightCorner);

        tilePosition1 = new(upLeftCorner.x,upLeftCorner.y,0);
        placedTilemap.SetTile(tilePosition1,previewTiles.upLeftCorner);

        tilePosition1 = new(bentLeftCorner.x,bentLeftCorner.y,0);
        placedTilemap.SetTile(tilePosition1,previewTiles.bentLeftCorner);

        tilePosition1 = new(bentRightCorner.x,bentRightCorner.y,0);
        placedTilemap.SetTile(tilePosition1,previewTiles.bentRightCorner);

        tilePosition1 = new(middleWall.x,middleWall.y,0);
        placedTilemap.SetTile(tilePosition1,previewTiles.middleWall);
    }

    public void ResetButton()
    {
        PlaceGuideTiles();
        PlacePreviewTile();
    }
}
