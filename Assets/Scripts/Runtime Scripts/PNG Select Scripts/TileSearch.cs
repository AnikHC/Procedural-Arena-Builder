using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class TileSearch
{
    public static Vector3Int Search(Camera camera, Tilemap tilemap)
    {
        TileBase tileBase;

        Vector3 mousePosition = camera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        Vector3Int tilePosition = tilemap.WorldToCell(mousePosition);

        tileBase = tilemap.GetTile(tilePosition);
        Debug.Log($"Selected Tile : {tileBase}. Position : {tilePosition}. Now it is empty");

        tilemap.SetTile(tilePosition,null);
        
        return tilePosition;
    }
}
