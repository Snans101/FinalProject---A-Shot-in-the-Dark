using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemy;   
    public float spawnInterval = 2f;
    public float startDelay = 1f;
    private MusicTrigger musicTrigger;

    private readonly List<Vector3> spawnPoints = new List<Vector3>();
    private void Update()
    {
        if(musicTrigger.followPlayer == true)
        {
            spawnInterval = 0.5f;
        }
    }
    private void Start()
    {
        musicTrigger = GameObject.Find("Hostage").GetComponent<MusicTrigger>();
        CacheSpawnPoints();
        InvokeRepeating(nameof(SpawnEnemy), startDelay, spawnInterval);
    }

    private void CacheSpawnPoints()
    {
        spawnPoints.Clear();

        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Floor"))
        {
            foreach (Tilemap map in obj.GetComponentsInChildren<Tilemap>())
            {
                foreach (Vector3Int cell in map.cellBounds.allPositionsWithin)
                {
                    if (!map.HasTile(cell)) continue;

                    Vector3 points = map.GetCellCenterWorld(cell);
                    points.z = 0f;
                    spawnPoints.Add(points);
                }
            }
        }
    }

    private void SpawnEnemy()
    {
        if (spawnPoints.Count == 0) return;
        Vector3 pos = spawnPoints[Random.Range(0, spawnPoints.Count)];
        Instantiate(enemy, pos, Quaternion.identity);
    }
}