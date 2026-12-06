using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class ToolManagerScript : MonoBehaviour
{
    public static ToolManagerScript instance;
    public HashSet<Vector2Int> floorPositions;
    public int floorCount;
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
    [TextArea(3,5)] public string savedFileLocation;

    [SerializeField]private SavingDungeonData savingDungeonData;
    [SerializeField]private LoadSavedDungeonData loadSavedDungeonData;
    [SerializeField]private TilemapVisualizer tilemapVisualizer;
    [SerializeField] private new Camera camera;
    [SerializeField] private GameObject trialPanel;


    void Awake()
    {
        instance = this;
        ClearContainers();
    }
    void OnEnable()
    {
        instance = this;
        ClearContainers();
    }
    void Start()
    {
        if (ScenePersistentScript.instance != null)
        {
            TileBaseData tileBaseData = ScenePersistentScript.instance.tileBaseData;
            tilemapVisualizer.floorTile = tileBaseData.floorTile;
            tilemapVisualizer.straightUpDown_Left = tileBaseData.UpDown_Left;
            tilemapVisualizer.straightUpDown_Right = tileBaseData.UpDown_Right;
            tilemapVisualizer.straightLeftRight_Up = tileBaseData.LeftRight_Up;
            tilemapVisualizer.straightLeftRight_Down = tileBaseData.LeftRight_Down;
            tilemapVisualizer.downRightCorner = tileBaseData.downRightCorner;
            tilemapVisualizer.downLeftCorner = tileBaseData.downLeftCorner;
            tilemapVisualizer.upRightCorner = tileBaseData.upRightCorner;
            tilemapVisualizer.upLeftCorner = tileBaseData.upLeftCorner;
            tilemapVisualizer.bentLeft = tileBaseData.bentLeftCorner;
            tilemapVisualizer.bentRight = tileBaseData.bentRightCorner;
            tilemapVisualizer.wallsInBetween = tileBaseData.middleWall;
            camera.backgroundColor = ScenePersistentScript.instance.bGColor;
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Mouse0) && trialPanel.activeSelf) trialPanel.SetActive(false);
    }

    public void ClearContainers()
    {
        floorPositions = new();
        floorCount = 0;
        wallsInBetween = new();
        straightUpDown_Left = new();
        straightUpDown_Right = new();
        straightLeftRight_Up = new();
        straightLeftRight_Down = new();
        downRightCorner = new();
        downLeftCorner = new();
        upRightCorner = new();
        upLeftCorner = new();
        bentLeft = new();
        bentRight = new();
    }

    public string SaveDungeon(string fileName)
    {
        string filePath = savingDungeonData.SaveData(fileName);
        return filePath;
    }
    public void LoadSavedData()
    {
        loadSavedDungeonData.LoadData();
    }
}
