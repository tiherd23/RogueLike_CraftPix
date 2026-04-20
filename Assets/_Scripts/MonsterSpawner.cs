using UnityEngine;
using System.Collections.Generic;

public class MonsterSpawner : MonoBehaviour
{
    public GameObject monsterPrefab; // Kéo Prefab Vampire vào đây
    public int monstersPerRoom = 2;   // Số lượng quái mỗi phòng

    private BSPDungeonGenerator dungeonGen;

    void Start()
    {
        dungeonGen = GetComponent<BSPDungeonGenerator>();
        // Đợi Dungeon tạo xong rồi mới Spawn quái
        Invoke("SpawnMonsters", 0.5f);
    }

    void SpawnMonsters()
    {
        if (dungeonGen == null || dungeonGen.rooms.Count == 0) return;

        // Bỏ qua phòng đầu tiên (phòng của Player)
        for (int i = 1; i < dungeonGen.rooms.Count; i++)
        {
            RectInt room = dungeonGen.rooms[i];

            for (int j = 0; j < monstersPerRoom; j++)
            {
                // Lấy vị trí ngẫu nhiên trong phòng
                float randomX = Random.Range(room.x + 2, room.xMax - 2);
                float randomY = Random.Range(room.y + 2, room.yMax - 2);
                Vector3 spawnPos = new Vector3(randomX, randomY, 0);

                Instantiate(monsterPrefab, spawnPos, Quaternion.identity);
            }
        }
    }
}