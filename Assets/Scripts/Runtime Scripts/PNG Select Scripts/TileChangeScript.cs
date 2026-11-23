using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using SFB;
using System;
using System.Numerics;
using Vector3 = UnityEngine.Vector3;
using Vector2 = UnityEngine.Vector2;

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
    [SerializeField] private Tilemap tilemap;

    [Header("Variables")]
    [SerializeField] private float pixelsPerUnit;
 
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Mouse0)) PlaceTile();
    }

    private void PlaceTile()
    {
        Vector3 mousePosition = camera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        Vector3Int tilePosition = tilemap.WorldToCell(mousePosition);
        if ((Vector2Int)tilePosition == LeftRight_Down)
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.LeftRight_Down = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == bentLeftCorner)
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.bentLeftCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == bentRightCorner)
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.bentRightCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == upLeftCorner)
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.upLeftCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == upRightCorner)
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.upRightCorner = selectedTileBase;
        }
        else if ((Vector2Int)tilePosition == middleWall)
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            ScenePersistentScript.instance.tileBaseData.middleWall = selectedTileBase;
        }
        else if (downRightCorner.Contains((Vector2Int)tilePosition))
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(downRightCorner.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.downRightCorner = selectedTileBase;
        }
        else if (downLeftCorner.Contains((Vector2Int)tilePosition))
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(downLeftCorner.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.downLeftCorner = selectedTileBase;
        }
        else if (LeftRight_Up.Contains((Vector2Int)tilePosition))
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(LeftRight_Up.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.LeftRight_Up = selectedTileBase;
        }
        else if (UpDown_Right.Contains((Vector2Int)tilePosition))
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(UpDown_Right.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.UpDown_Right = selectedTileBase;
        }
        else if (UpDown_Left.Contains((Vector2Int)tilePosition))
        {
            var selectedTileBase = WriteTileData(tilePosition);
            if(selectedTileBase == null) return;
            PlaceRemainingTiles(UpDown_Left.ToList(),selectedTileBase);
            ScenePersistentScript.instance.tileBaseData.UpDown_Left = selectedTileBase;
        }
        else if (floorTile.Contains((Vector2Int)tilePosition))
        {
            var selectedTileBase = WriteTileData(tilePosition);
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

    public TileBase WriteTileData(Vector3Int tilePosition)
    {
        string[] filePath = StandaloneFileBrowser.OpenFilePanel("Select PNG","","png",false);
        if(filePath.Length == 0) return null;
        string selectedFilePath = filePath[0];
            
        TileBase selectedTileBase = CreateTileFromPng(selectedFilePath);
        tilemap.SetTile(tilePosition,selectedTileBase);

        return selectedTileBase;
    }

    private void PlaceRemainingTiles(List<Vector2Int> positions, TileBase tile)
    {
        foreach (var position in positions)
        {
            tilemap.SetTile((Vector3Int)position,tile);
        }
    }
}
