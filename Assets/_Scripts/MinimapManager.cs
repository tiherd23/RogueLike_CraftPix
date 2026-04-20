using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MinimapManager : MonoBehaviour
{
    public BSPDungeonGenerator generator;
    public RectTransform minimapFrame;
    public GameObject roomIconPrefab;    // Prefab ô vuông trắng (Size mặc định ví dụ 40x40)
    public GameObject linePrefab;        // Prefab gạch nối (Size ví dụ 40x6)
    public Transform playerTransform;

    [Header("UI Grid Settings")]
    public float uiSpacing = 60f;        // Khoảng cách giữa các ô trên UI
    public float dimAlpha = 0.3f;        // Độ mờ cho phòng lân cận có đường nối
    public float brightAlpha = 1f;       // Độ sáng cho phòng đã vào

    private Dictionary<Vector2Int, Image> roomIcons = new Dictionary<Vector2Int, Image>();
    private Dictionary<string, Image> connectionLines = new Dictionary<string, Image>();
    private HashSet<Vector2Int> visitedGrids = new HashSet<Vector2Int>();

    public void DrawMinimap()
    {
        // 1. Dọn dẹp sạch sẽ map cũ
        foreach (Transform child in minimapFrame) Destroy(child.gameObject);
        roomIcons.Clear();
        connectionLines.Clear();
        visitedGrids.Clear();

        if (generator == null || generator.gridPositions.Count == 0) return;

        // 2. Vẽ tất cả các ô phòng (Icon) trước
        foreach (Vector2Int gridPos in generator.gridPositions)
        {
            GameObject icon = Instantiate(roomIconPrefab, minimapFrame);
            RectTransform rt = icon.GetComponent<RectTransform>();

            // Căn giữa ma trận 3x3 (vị trí 1,1 là tâm (0,0) của Frame)
            rt.anchoredPosition = new Vector2(gridPos.x - 1, gridPos.y - 1) * uiSpacing;

            Image img = icon.GetComponent<Image>();
            Color c = img.color; c.a = 0; img.color = c; // Tàng hình lúc đầu
            roomIcons.Add(gridPos, img);
        }

        // 3. Vẽ tất cả các đường nối (Line) dựa trên adjList thực tế của Generator
        foreach (var entry in generator.adjList)
        {
            Vector2Int from = entry.Key;
            foreach (Vector2Int to in entry.Value)
            {
                string key = GetLineKey(from, to);
                // Đảm bảo mỗi đường nối chỉ vẽ 1 lần (vì đây là liên kết 2 chiều)
                if (!connectionLines.ContainsKey(key))
                {
                    DrawLine(from, to, key);
                }
            }
        }
    }

    void DrawLine(Vector2Int a, Vector2Int b, string key)
    {
        GameObject line = Instantiate(linePrefab, minimapFrame);
        RectTransform rt = line.GetComponent<RectTransform>();

        // Vị trí đường nối nằm ở giữa 2 phòng
        rt.anchoredPosition = (new Vector2(a.x + b.x - 2, a.y + b.y - 2) / 2f) * uiSpacing;

        // Tự động xoay dọc/ngang dựa trên tọa độ x, y
        if (a.x != b.x) rt.sizeDelta = new Vector2(uiSpacing - 10, 6); // Nối ngang
        else rt.sizeDelta = new Vector2(6, uiSpacing - 10); // Nối dọc

        Image img = line.GetComponent<Image>();
        Color c = img.color; c.a = 0; img.color = c;
        line.transform.SetAsFirstSibling(); // Đưa đường nối nằm dưới ô vuông phòng

        connectionLines.Add(key, img);
    }

    string GetLineKey(Vector2Int a, Vector2Int b)
    {
        // Tạo key duy nhất không phụ thuộc thứ tự (A-B hay B-A đều như nhau)
        return (a.x + a.y < b.x + b.y) ? a + "-" + b : b + "-" + a;
    }

    void Update()
    {
        if (playerTransform == null || generator == null || generator.rooms.Count == 0) return;

        // Lấy vị trí Player dưới dạng số nguyên
        Vector2Int pPos = new Vector2Int(Mathf.FloorToInt(playerTransform.position.x), Mathf.FloorToInt(playerTransform.position.y));

        // Kiểm tra xem Player đang thực sự đứng trong phòng nào (theo Rect của Generator)
        for (int i = 0; i < generator.rooms.Count; i++)
        {
            if (generator.rooms[i].Contains(pPos))
            {
                Reveal(generator.gridPositions[i]);
                break;
            }
        }
    }

    void Reveal(Vector2Int grid)
    {
        if (!roomIcons.ContainsKey(grid)) return;

        // 1. Sáng rực phòng hiện tại
        SetAlpha(roomIcons[grid], brightAlpha);
        visitedGrids.Add(grid);

        // 2. CHỈ hiện mờ các phòng có đường nối trực tiếp trong adjList
        if (generator.adjList.ContainsKey(grid))
        {
            foreach (Vector2Int neighbor in generator.adjList[grid])
            {
                // Hiện mờ phòng hàng xóm (nếu chưa đi qua)
                if (roomIcons.ContainsKey(neighbor))
                {
                    if (!visitedGrids.Contains(neighbor))
                        SetAlpha(roomIcons[neighbor], dimAlpha);

                    // Hiện mờ đường nối giữa phòng hiện tại và hàng xóm đó
                    string key = GetLineKey(grid, neighbor);
                    if (connectionLines.ContainsKey(key))
                        SetAlpha(connectionLines[key], dimAlpha);
                }
            }
        }
    }

    void SetAlpha(Image img, float a)
    {
        if (img == null) return;
        // Chỉ cập nhật nếu độ sáng mới cao hơn độ sáng cũ (tránh làm mờ phòng đã sáng)
        if (a > img.color.a)
        {
            Color c = img.color;
            c.a = a;
            img.color = c;
        }
    }
}