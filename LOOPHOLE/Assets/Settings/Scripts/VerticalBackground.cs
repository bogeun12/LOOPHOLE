using UnityEngine;

public class VerticalBackground : MonoBehaviour
{
    [Header("카메라와 배경 설정")]
    public Transform mainCamera;
    public float bgHeight = 10f;

    [Header("아이템 랜덤 스폰 설정")]
    public GameObject[] itemPrefabs;
    [Range(0, 100)] public float spawnChance = 80f;
    public int maxItemsPerSpawn = 2;

    [Header("텔레포트 스폰 설정")]
    public GameObject teleportPrefab;
    [Range(0, 100)] public float teleportSpawnChance = 40f;

    [Header("가시 함정 스폰 설정")]
    public GameObject trapPrefab;
    [Range(0, 100)] public float trapSpawnChance = 60f;
    public float trapSpacing = 1.2f;
    [Header("가시 개수 확률 (합쳐서 100)")]
    public float chanceFor1Trap = 60f;
    public float chanceFor2Traps = 30f;
    public float chanceFor3Traps = 10f;

   
    [Header("가짜 포탈 함정 스폰 설정")]
    public GameObject deathPortalPrefab; 
    [Range(0, 100)] public float deathPortalSpawnChance = 30f; 

    [Header("레이저 함정 스폰 설정")]
    public GameObject laserPrefab; 
    [Range(0, 100)] public float laserSpawnChance = 20f;

    [Header("벽 및 등장 범위 좌표 설정")]
    public float leftWallX = -4.5f;
    public float rightWallX = 4.5f;
    public float minX = -3f;
    public float maxX = 3f;

    private static bool lastBackgroundHadTeleport = false;

    void Update()
    {
        if (mainCamera.position.y - transform.position.y >= bgHeight)
        {
            Vector3 newPos = transform.position;
            newPos.y += bgHeight * 2f;
            transform.position = newPos;

    
            TrySpawnItem(newPos.y);
            TrySpawnTeleports(newPos.y);
            TrySpawnTraps(newPos.y);
            TrySpawnDeathPortals(newPos.y); 
        }
        else if (mainCamera.position.y - transform.position.y <= -bgHeight)
        {
            Vector3 newPos = transform.position;
            newPos.y -= bgHeight * 2f;
            transform.position = newPos;
        }
    }

    void TrySpawnItem(float centerY)
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0) return;

        if (Random.Range(0f, 100f) <= spawnChance)
        {
            int spawnCount = Random.Range(1, maxItemsPerSpawn + 1);
            for (int i = 0; i < spawnCount; i++)
            {
                int randomIndex = Random.Range(0, itemPrefabs.Length);
                float randomX = Random.Range(minX, maxX);
                float randomY = Random.Range(centerY - (bgHeight / 2.5f), centerY + (bgHeight / 2.5f));
                Vector3 spawnPos = new Vector3(randomX, randomY, 0f);
                Instantiate(itemPrefabs[randomIndex], spawnPos, Quaternion.identity);
            }
        }
    }

    void TrySpawnTeleports(float centerY)
    {
        if (teleportPrefab == null) return;

        if (lastBackgroundHadTeleport)
        {
            lastBackgroundHadTeleport = false;
            return;
        }

        if (Random.Range(0f, 100f) <= teleportSpawnChance)
        {
            float ax = Random.Range(minX, maxX);
            float ay = Random.Range(centerY - (bgHeight / 3f), centerY - (bgHeight / 10f));
            GameObject teleportA = Instantiate(teleportPrefab, new Vector3(ax, ay, 0f), Quaternion.identity);

            float bx = Random.Range(minX, maxX);
            float by = Random.Range(centerY + (bgHeight / 10f), centerY + (bgHeight / 3f));
            GameObject teleportB = Instantiate(teleportPrefab, new Vector3(bx, by, 0f), Quaternion.identity);

            Teleport tA = teleportA.GetComponent<Teleport>();
            Teleport tB = teleportB.GetComponent<Teleport>();

            if (tA != null && tB != null)
            {
                tA.destination = teleportB.transform;
                tB.destination = teleportA.transform;
            }

            lastBackgroundHadTeleport = true;
        }
    }

    int GetRandomTrapCount()
    {
        float roll = Random.Range(0f, 100f);
        if (roll <= chanceFor1Trap) return 1;
        else if (roll <= chanceFor1Trap + chanceFor2Traps) return 2;
        else return 3;
    }

    void TrySpawnTraps(float centerY)
    {
        if (trapPrefab == null) return;

        if (Random.Range(0f, 100f) <= trapSpawnChance)
        {
            float baseY = Random.Range(centerY - (bgHeight / 2.5f), centerY + (bgHeight / 2.5f));
            int trapCount = GetRandomTrapCount();
            for (int i = 0; i < trapCount; i++)
            {
                Vector3 spawnPos = new Vector3(leftWallX, baseY + (i * trapSpacing), 0f);
                Instantiate(trapPrefab, spawnPos, Quaternion.Euler(0f, 0f, -90f));
            }
        }

        if (Random.Range(0f, 100f) <= trapSpawnChance)
        {
            float baseY = Random.Range(centerY - (bgHeight / 2.5f), centerY + (bgHeight / 2.5f));
            int trapCount = GetRandomTrapCount();
            for (int i = 0; i < trapCount; i++)
            {
                Vector3 spawnPos = new Vector3(rightWallX, baseY + (i * trapSpacing), 0f);
                Instantiate(trapPrefab, spawnPos, Quaternion.Euler(0f, 0f, 90f));
            }
        }
        if (laserPrefab != null && Random.Range(0f, 100f) <= laserSpawnChance)
        {
            
            float spawnX = transform.position.x;

       
            float spawnY = Random.Range(centerY - (bgHeight * 0.4f), centerY + (bgHeight * 0.4f));

            Instantiate(laserPrefab, new Vector3(spawnX, spawnY, 0f), Quaternion.identity);
        }
    }


    void TrySpawnDeathPortals(float centerY)
    {
        if (deathPortalPrefab == null) return;

        if (Random.Range(0f, 100f) <= deathPortalSpawnChance)
        {
    
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(centerY - (bgHeight / 2.5f), centerY + (bgHeight / 2.5f));
            Vector3 spawnPos = new Vector3(randomX, randomY, 0f);

       
            Instantiate(deathPortalPrefab, spawnPos, Quaternion.identity);
        }
    }
}