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
using UnityEngine.UI;
using TMPro;
using Unity.VectorGraphics;

[Serializable]
public class TileTextureData
{
    public Texture2D floorTile;
    public Texture2D UpDown_Left;
    public Texture2D UpDown_Right;
    public Texture2D LeftRight_Up;
    public Texture2D LeftRight_Down;
    public Texture2D downRightCorner;
    public Texture2D downLeftCorner;
    public Texture2D upRightCorner;
    public Texture2D upLeftCorner;
    public Texture2D bentLeftCorner;
    public Texture2D bentRightCorner;
    public Texture2D middleWall;
    private TileTextureData tileTextureData;

    public TileTextureData()
    {
        floorTile = null;
        UpDown_Left = null;
        UpDown_Right = null;
        LeftRight_Up = null;
        LeftRight_Down = null;
        downRightCorner = null;
        downLeftCorner = null;
        upRightCorner = null;
        upLeftCorner = null;
        bentLeftCorner = null;
        bentRightCorner = null;
        middleWall = null;
    }

    public TileTextureData(TileTextureData data)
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

public class TileChangeScript : MonoBehaviour
{
    #region Variables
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
    [SerializeField] private TMP_InputField pixelCountInputField;


    [Header("Variables")]
    [SerializeField] public TileBaseData guideTiles;
    [SerializeField] private float pixelsPerUnit;
    public TileTextureData tileTextureData;
    [SerializeField] private TileBaseData previewTiles;
    #endregion

    private void OnEnable()
    {
        pixelCountInputField.onValueChanged.AddListener(PixelCountChange);
    }

    private void Awake()
    {
        previewTiles = new(ScenePersistentScript.instance.tileBaseDataSaved);
        camera.backgroundColor = ScenePersistentScript.instance.bGColor;
        PlaceGuideTiles();
        PlacePreviewTile();
        tileTextureData = new(ScenePersistentScript.instance.tileTextureData);
        ChangeTileSize();
    }
    private void Update()
    {
        // Add !FileBrowser.IsOpen so clicks inside the file browser don't trigger PlaceTile() again
        if (!FileBrowser.IsOpen && Input.GetKeyDown(KeyCode.Mouse0)) 
        {
            _ = PlaceTile(); // Using '_ =' silences the compiler warning for calling an async Task in Update
        }
    }

    #region Tile Manipulation
    private async Task PlaceTile()
    {
        Vector3 mousePosition = camera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        Vector3Int tilePosition = placedTilemap.WorldToCell(mousePosition);
        if ((Vector2Int)tilePosition == LeftRight_Down)
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.LeftRight_Down = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.LeftRight_Down = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == bentLeftCorner)
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.bentLeftCorner = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.bentLeftCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == bentRightCorner)
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.bentRightCorner = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.bentRightCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == upLeftCorner)
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.upLeftCorner = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.upLeftCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == upRightCorner)
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.upRightCorner = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.upRightCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == middleWall)
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.middleWall = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.middleWall = selectedTileBase;
        }
        else if (downRightCorner.Contains((Vector2Int)tilePosition))
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.downRightCorner = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(downRightCorner.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.downRightCorner = selectedTileBase;
        }
        else if (downLeftCorner.Contains((Vector2Int)tilePosition))
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.downLeftCorner = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(downLeftCorner.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.downLeftCorner = selectedTileBase;
        }
        else if (LeftRight_Up.Contains((Vector2Int)tilePosition))
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.LeftRight_Up = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(LeftRight_Up.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.LeftRight_Up = selectedTileBase;
        }
        else if (UpDown_Right.Contains((Vector2Int)tilePosition))
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.UpDown_Right = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(UpDown_Right.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.UpDown_Right = selectedTileBase;
        }
        else if (UpDown_Left.Contains((Vector2Int)tilePosition))
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.UpDown_Left = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(UpDown_Left.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.UpDown_Left = selectedTileBase;
        }
        else if (floorTile.Contains((Vector2Int)tilePosition))
        {
            Texture2D selectedTileTexture = await GetTextureForPNGFilePath(tilePosition);
            tileTextureData.floorTile = selectedTileTexture;
            TileBase selectedTileBase = PlaceTileFromTexture(tilePosition,selectedTileTexture,pixelsPerUnit);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(floorTile.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.floorTile = selectedTileBase;
        }
        else
        {
            return;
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
    private void ChangeTileSize()
    {
        if(tileTextureData.floorTile!=null){
            TileBase tileBase = null;
            foreach (var position in floorTile)
            {
                Vector3Int tilePosition = new(position.x,position.y,0);
                tileBase = PlaceTileFromTexture(tilePosition,tileTextureData.floorTile,pixelsPerUnit);
            }
            ScenePersistentScript.instance.tileBaseData.floorTile = tileBase;
        }

        if(tileTextureData.UpDown_Left!=null){
            TileBase tileBase = null;
            foreach (var position in UpDown_Left)
            {
                Vector3Int tilePosition = new(position.x,position.y,0);
                tileBase = PlaceTileFromTexture(tilePosition,tileTextureData.UpDown_Left,pixelsPerUnit);
            }
            ScenePersistentScript.instance.tileBaseData.UpDown_Left = tileBase;
        }

        if(tileTextureData.UpDown_Right!=null){
            TileBase tileBase = null;
            foreach (var position in UpDown_Right)
            {
                Vector3Int tilePosition = new(position.x,position.y,0);
                tileBase = PlaceTileFromTexture(tilePosition,tileTextureData.UpDown_Right,pixelsPerUnit);
            }
            ScenePersistentScript.instance.tileBaseData.UpDown_Right = tileBase;
        }

        if(tileTextureData.LeftRight_Up!=null){
            TileBase tileBase = null;
            foreach (var position in LeftRight_Up)
            {
                Vector3Int tilePosition = new(position.x,position.y,0);
                tileBase = PlaceTileFromTexture(tilePosition,tileTextureData.LeftRight_Up,pixelsPerUnit);
            }
            ScenePersistentScript.instance.tileBaseData.LeftRight_Up = tileBase;
        }

        if(tileTextureData.downRightCorner!=null){
            TileBase tileBase = null;
            foreach (var position in downRightCorner)
            {
                Vector3Int tilePosition = new(position.x,position.y,0);
                tileBase = PlaceTileFromTexture(tilePosition,tileTextureData.downRightCorner,pixelsPerUnit);
            }
            ScenePersistentScript.instance.tileBaseData.downRightCorner = tileBase;
        }

        if(tileTextureData.downLeftCorner!=null){
            TileBase tileBase = null;
            foreach (var position in downLeftCorner)
            {
                Vector3Int tilePosition = new(position.x,position.y,0);
                tileBase = PlaceTileFromTexture(tilePosition,tileTextureData.downLeftCorner,pixelsPerUnit);
            }
            ScenePersistentScript.instance.tileBaseData.downLeftCorner = tileBase;
        }

        if(tileTextureData.LeftRight_Down!=null)
        {
            Vector3Int tilePosition1 = new(LeftRight_Down.x,LeftRight_Down.y,0);
            TileBase tileBase1 = null;
            tileBase1 = PlaceTileFromTexture(tilePosition1,tileTextureData.LeftRight_Down,pixelsPerUnit);
            ScenePersistentScript.instance.tileBaseData.LeftRight_Down = tileBase1;
        }   

        if(tileTextureData.upRightCorner!=null)
        {
            Vector3Int tilePosition1 = new(upRightCorner.x,upRightCorner.y,0);
            TileBase tileBase1 = null;
            tileBase1 = PlaceTileFromTexture(tilePosition1,tileTextureData.upRightCorner,pixelsPerUnit);
            ScenePersistentScript.instance.tileBaseData.upRightCorner = tileBase1;
        }   

        if(tileTextureData.upLeftCorner!=null)
        {
            Vector3Int tilePosition1 = new(upLeftCorner.x,upLeftCorner.y,0);
            TileBase tileBase1 = null;
            tileBase1 = PlaceTileFromTexture(tilePosition1,tileTextureData.upLeftCorner,pixelsPerUnit);
            ScenePersistentScript.instance.tileBaseData.upLeftCorner = tileBase1;
        }   
        
        if(tileTextureData.bentLeftCorner!=null)
        {
            Vector3Int tilePosition1 = new(bentLeftCorner.x,bentLeftCorner.y,0);
            TileBase tileBase1 = null;
            tileBase1 = PlaceTileFromTexture(tilePosition1,tileTextureData.bentLeftCorner,pixelsPerUnit);
            ScenePersistentScript.instance.tileBaseData.bentLeftCorner = tileBase1;
        }   

        if(tileTextureData.bentRightCorner!=null)
        {
            Vector3Int tilePosition1 = new(bentRightCorner.x,bentRightCorner.y,0);
            TileBase tileBase1 = null;
            tileBase1 = PlaceTileFromTexture(tilePosition1,tileTextureData.bentRightCorner,pixelsPerUnit);
            ScenePersistentScript.instance.tileBaseData.bentRightCorner = tileBase1;
        }  

        if(tileTextureData.middleWall!=null)
        {
            Vector3Int tilePosition1 = new(middleWall.x,middleWall.y,0);
            TileBase tileBase1 = null;
            tileBase1 = PlaceTileFromTexture(tilePosition1,tileTextureData.middleWall,pixelsPerUnit);
            ScenePersistentScript.instance.tileBaseData.middleWall = tileBase1;
        }
    }
    #endregion

    #region Creation Region
    public async Task<Texture2D> GetTextureForPNGFilePath(Vector3Int tilePosition)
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

        Texture2D texture = CreateTextureFromPng(selectedFilePath);
        return texture;
    }
    private TileBase PlaceTileFromTexture(Vector3Int tilePosition, Texture2D texture, float pixelsPerUnit)
    {
        TileBase selectedTileBase = CreateTileFromTexture(texture,pixelsPerUnit);
        placedTilemap.SetTile(tilePosition, selectedTileBase);
        guideTilemap.SetTile(tilePosition, null);

        // Returns the TileBase just like your original code!
        return selectedTileBase;
    }
    public Texture2D CreateTextureFromPng(string filePath)
    {
        if (!File.Exists(filePath)) return null;

        byte[] fileData = File.ReadAllBytes(filePath);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(fileData);
        texture.filterMode = FilterMode.Point;

        return texture;        
    }
    public TileBase CreateTileFromTexture(Texture2D texture,float pixelsPerUnit)
    {
        Rect rect = new Rect(0, 0, texture.width, texture.height);
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        Sprite sprite = Sprite.Create(texture, rect, pivot, pixelsPerUnit);

        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;

        return tile;
    }
    #endregion

    #region Redundancy Optimizers
    private void PlaceRemainingTiles(List<Vector2Int> positions, TileBase tile)
    {
        foreach (var position in positions)
        {
            placedTilemap.SetTile((Vector3Int)position,tile);
            guideTilemap.SetTile((Vector3Int)position,null);
        }
    }
    #endregion

    #region Helper Functions
    public void ResetButton()
    {
        PlaceGuideTiles();
        PlacePreviewTile();
        tileTextureData = new();
        ScenePersistentScript.instance.tileBaseData = new(ScenePersistentScript.instance.tileBaseDataSaved);
        ScenePersistentScript.instance.tileTextureData = new();
    }
    private void PixelCountChange(string hello)
    {
        if (int.TryParse(pixelCountInputField.text, out int pixelCount))
        {
            pixelsPerUnit = pixelCount;
            ChangeTileSize();
        }
    }
    #endregion
}
