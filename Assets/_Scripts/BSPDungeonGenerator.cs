using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class BSPDungeonGenerator : MonoBehaviour
{
    [Header("Minimap Integration")]
    public MinimapManager minimapManager;

    [Header("Game Flow & Portal")]
    public GameObject gatePrefab;
    public int currentLevel = 1;
    [Range(0.1f, 1f)] public float clearThreshold = 0.8f;

    [Header("UI Stage Settings")]
    public TMP_Text stageText;

    [Header("UI Progress Bar")]
    public Image gateFillImage;

    private int totalEnemiesInLevel = 0;
    private int enemiesDefeated = 0;
    private bool portalOpened = false;
    private GameObject currentPortal;

    // BỔ SUNG: Danh sách quản lý vật phẩm (Bình máu, mana...)
    private List<GameObject> spawnedItems = new List<GameObject>();

    public bool IsPortalOpened() => portalOpened;

    [Header("Tilemap Setup")]
    public Tilemap groundMap;
    public Tilemap waterMap;
    public Tilemap decorationMap;
    public Tilemap objectMap;
    public Tilemap wallMap;

    [Header("Gạch Sàn (Ngẫu nhiên)")]
    public TileBase[] groundTiles;

    [Header("Vũng nước")]
    public TileBase[] waterTiles;
    [Range(0, 1)] public float waterChance = 0.05f;

    [Header("Gạch Tường (Duy nhất)")]
    public TileBase wallTile;

    [Header("Trang trí (Lá, cỏ...)")]
    public TileBase[] leafTiles;
    [Range(0, 1)] public float leafChance = 0.1f;

    [Header("Vật phẩm (Thùng, bình, rương...)")]
    public TileBase[] objectTiles;
    [Range(0, 1)] public float objectChance = 0.05f;
    public int objectWallBuffer = 2;

    [Header("Enemy Setup")]
    public GameObject orcPrefab;
    public GameObject vampirePrefab;
    [Range(0, 10)] public int maxEnemiesPerRoom = 3;
    private List<GameObject> spawnedEnemies = new List<GameObject>();

    [Header("Dungeon Settings (3x3 Matrix)")]
    public int roomSize = 14;
    public int corridorLength = 6;
    [Range(5, 9)] public int targetRoomCount = 7;

    [Header("Player Setup")]
    public GameObject player;

    [HideInInspector] public List<RectInt> rooms = new List<RectInt>();
    [HideInInspector] public List<Vector2Int> gridPositions = new List<Vector2Int>();
    private HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();
    public Dictionary<Vector2Int, List<Vector2Int>> adjList = new Dictionary<Vector2Int, List<Vector2Int>>();

    void Start() { GenerateDungeon(); }

    public void GenerateDungeon()
    {
        if (groundTiles == null || groundTiles.Length == 0 || wallTile == null) return;

        // 1. DỌN DẸP CŨ
        // Dọn quái (bao gồm cả xác quái nếu xác là cùng một GameObject)
        foreach (var enemy in spawnedEnemies) if (enemy != null) Destroy(enemy);
        spawnedEnemies.Clear();

        // BỔ SUNG: Dọn dẹp bình máu, mana cũ
        foreach (var item in spawnedItems) if (item != null) Destroy(item);
        spawnedItems.Clear();

        if (currentPortal != null) Destroy(currentPortal);

        groundMap.ClearAllTiles();
        wallMap.ClearAllTiles();
        if (waterMap != null) waterMap.ClearAllTiles();
        if (decorationMap != null) decorationMap.ClearAllTiles();
        if (objectMap != null) objectMap.ClearAllTiles();

        rooms.Clear();
        gridPositions.Clear();
        floorPositions.Clear();
        adjList.Clear();

        totalEnemiesInLevel = 0;
        enemiesDefeated = 0;
        portalOpened = false;

        if (gateFillImage != null) gateFillImage.fillAmount = 0f;

        UpdateStageUI();

        GenerateMatrixLayout();
        DrawDungeon();
        SpawnPlayer();

        SpawnAllEnemies();
        SpawnRandomPortal();

        if (minimapManager != null) minimapManager.DrawMinimap();

        Debug.Log($"Màn {currentLevel} sinh ra {totalEnemiesInLevel} quái. Cần giết {Mathf.CeilToInt(totalEnemiesInLevel * clearThreshold)} con để mở cổng.");
    }

    // BỔ SUNG: Hàm để các script khác đăng ký vật phẩm rơi ra
    public void RegisterDroppedItem(GameObject item)
    {
        if (item != null) spawnedItems.Add(item);
    }

    void UpdateStageUI()
    {
        if (stageText != null)
        {
            stageText.text = "STAGE " + currentLevel;
        }
    }

    public void GoToNextLevel()
    {
        currentLevel++;
        GenerateDungeon();
    }

    void SpawnRandomPortal()
    {
        if (gatePrefab == null || rooms.Count < 2) return;

        int randomIndex = Random.Range(1, rooms.Count);
        RectInt room = rooms[randomIndex];
        Vector3 worldPos = groundMap.GetCellCenterWorld(new Vector3Int(Mathf.RoundToInt(room.center.x), Mathf.RoundToInt(room.center.y), 0));
        worldPos.z = 0;

        currentPortal = Instantiate(gatePrefab, worldPos, Quaternion.identity);
        Animator anim = currentPortal.GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Close");
    }

    public void OnEnemyDefeated()
    {
        if (portalOpened) return;
        enemiesDefeated++;

        if (gateFillImage != null)
        {
            float targetCount = totalEnemiesInLevel * clearThreshold;
            gateFillImage.fillAmount = Mathf.Clamp01((float)enemiesDefeated / targetCount);
        }

        if ((float)enemiesDefeated / totalEnemiesInLevel >= clearThreshold)
        {
            portalOpened = true;
            if (gateFillImage != null) gateFillImage.fillAmount = 1f;

            if (currentPortal != null)
            {
                Animator anim = currentPortal.GetComponent<Animator>();
                if (anim != null) anim.SetTrigger("Open");
                Debug.Log("Cổng đã mở!");
            }
        }
    }

    void SpawnAllEnemies()
    {
        if (orcPrefab == null && vampirePrefab == null) return;
        totalEnemiesInLevel = 0;

        for (int i = 1; i < rooms.Count; i++)
        {
            int count = Random.Range(1, maxEnemiesPerRoom + 1);
            for (int j = 0; j < count; j++)
            {
                Vector2Int p = new Vector2Int(
                    Random.Range(rooms[i].x + 2, rooms[i].xMax - 2),
                    Random.Range(rooms[i].y + 2, rooms[i].yMax - 2)
                );
                Vector3 worldPos = groundMap.GetCellCenterWorld((Vector3Int)p);
                GameObject prefab = (Random.value > 0.5f && vampirePrefab != null) ? vampirePrefab : orcPrefab;
                if (prefab == null) continue;

                GameObject enemy = Instantiate(prefab, worldPos, Quaternion.identity);
                EnemyHealth hp = enemy.GetComponent<EnemyHealth>();
                if (hp != null) hp.maxHealth *= Mathf.Pow(1.2f, currentLevel - 1);

                // --- BỔ SUNG: Tăng sát thương (ATK) theo Stage ---
                // Kiểm tra nếu là Orc
                OrcAI orc = enemy.GetComponent<OrcAI>();
                if (orc != null) orc.attackDamage *= Mathf.Pow(1.1f, currentLevel - 1);

                // Kiểm tra nếu là Vampire
                VampireAI vampire = enemy.GetComponent<VampireAI>();
                if (vampire != null) vampire.damage *= Mathf.Pow(1.1f, currentLevel - 1);
                // ------------------------------------------------

                spawnedEnemies.Add(enemy);
                totalEnemiesInLevel++;
            }
        }
    }

    // --- Các hàm thuật toán tạo map giữ nguyên 100% ---
    void GenerateMatrixLayout()
    {
        Vector2Int currentGrid = new Vector2Int(Random.Range(0, 3), Random.Range(0, 3));
        gridPositions.Add(currentGrid);
        int safetyNet = 0;
        while (gridPositions.Count < targetRoomCount && safetyNet < 100)
        {
            safetyNet++;
            Vector2Int randomRoot = gridPositions[Random.Range(0, gridPositions.Count)];
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            Vector2Int nextGrid = randomRoot + dirs[Random.Range(0, 4)];
            if (nextGrid.x >= 0 && nextGrid.x < 3 && nextGrid.y >= 0 && nextGrid.y < 3)
            {
                if (!gridPositions.Contains(nextGrid))
                {
                    gridPositions.Add(nextGrid);
                    ConnectGrids(randomRoot, nextGrid);
                    RegisterConnection(randomRoot, nextGrid);
                }
            }
        }
        foreach (Vector2Int grid in gridPositions)
        {
            int worldX = grid.x * (roomSize + corridorLength);
            int worldY = grid.y * (roomSize + corridorLength);
            RectInt newRoom = new RectInt(worldX, worldY, roomSize, roomSize);
            rooms.Add(newRoom);
            for (int x = newRoom.x; x < newRoom.xMax; x++)
                for (int y = newRoom.y; y < newRoom.yMax; y++)
                    floorPositions.Add(new Vector2Int(x, y));
        }
    }

    void RegisterConnection(Vector2Int a, Vector2Int b)
    {
        if (!adjList.ContainsKey(a)) adjList[a] = new List<Vector2Int>();
        if (!adjList.ContainsKey(b)) adjList[b] = new List<Vector2Int>();
        if (!adjList[a].Contains(b)) adjList[a].Add(b);
        if (!adjList[b].Contains(a)) adjList[b].Add(a);
    }

    void ConnectGrids(Vector2Int a, Vector2Int b)
    {
        int step = roomSize + corridorLength;
        Vector2Int start = new Vector2Int(a.x * step + roomSize / 2, a.y * step + roomSize / 2);
        Vector2Int end = new Vector2Int(b.x * step + roomSize / 2, b.y * step + roomSize / 2);
        Vector2Int temp = start;
        while (temp.x != end.x) { AddCorridorTile(temp); temp.x += (end.x > temp.x) ? 1 : -1; }
        while (temp.y != end.y) { AddCorridorTile(temp); temp.y += (end.y > temp.y) ? 1 : -1; }
    }

    void AddCorridorTile(Vector2Int pos)
    {
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                floorPositions.Add(new Vector2Int(pos.x + x, pos.y + y));
    }

    void DrawDungeon()
    {
        if (rooms.Count == 0) return;
        Vector2 spawnCenter = rooms[0].center;
        foreach (var pos in floorPositions)
        {
            Vector3Int pos3 = new Vector3Int(pos.x, pos.y, 0);
            groundMap.SetTile(pos3, groundTiles[Random.Range(0, groundTiles.Length)]);
            if (IsInRoom(pos))
            {
                if (Vector2.Distance((Vector2)pos, spawnCenter) > 3f)
                {
                    if (!IsNearWall(pos, objectWallBuffer) && Random.value < objectChance)
                        objectMap.SetTile(pos3, objectTiles[Random.Range(0, objectTiles.Length)]);
                }
                if (Random.value < leafChance)
                    decorationMap.SetTile(pos3, leafTiles[Random.Range(0, leafTiles.Length)]);
                if (waterTiles != null && waterTiles.Length > 0 && Random.value < waterChance)
                {
                    waterMap.SetTile(pos3, waterTiles[Random.Range(0, waterTiles.Length)]);
                }
            }
        }
        foreach (var pos in floorPositions)
        {
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    Vector2Int n = pos + new Vector2Int(x, y);
                    if (!floorPositions.Contains(n))
                        wallMap.SetTile(new Vector3Int(n.x, n.y, 0), wallTile);
                }
            }
        }
    }

    bool IsInRoom(Vector2Int pos)
    {
        foreach (var r in rooms) if (r.Contains(pos)) return true;
        return false;
    }

    bool IsNearWall(Vector2Int pos, int radius)
    {
        for (int x = -radius; x <= radius; x++)
            for (int y = -radius; y <= radius; y++)
                if (!floorPositions.Contains(pos + new Vector2Int(x, y))) return true;
        return false;
    }

    void SpawnPlayer()
    {
        if (player && rooms.Count > 0)
        {
            Vector3Int centerTile = new Vector3Int(
                Mathf.RoundToInt(rooms[0].center.x),
                Mathf.RoundToInt(rooms[0].center.y),
                0
            );
            player.transform.position = groundMap.GetCellCenterWorld(centerTile);
        }
    }
}