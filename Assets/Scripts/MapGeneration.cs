using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGeneration : MonoBehaviour
{
    [SerializeField] private float fallSpeed;
    [SerializeField] private float minFallRate, maxFallRate;
    [SerializeField] private Transform objectsToFall;
    [SerializeField] private Transform playerSpawn;
    [SerializeField] private Transform objectSpawns;
    [SerializeField] private Transform cameraPosition;
    [SerializeField] private float cameraMoveSpeed;
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private GameObject bulletPickup;
    [SerializeField] private AudioSource blockLandSound;

    private bool levelGenerating;
    private bool cameraMoving;
    private Transform[] blocks;
    private List<Transform> movingBlocks = new List<Transform>();


    void Start()
    {
        cameraMoving = true;
        transform.position = transform.position - (playerSpawn.localPosition);
        levelGenerating = true;

        blocks = new Transform[objectsToFall.childCount];
        int i = 0;
        foreach(Transform child in objectsToFall)
        {
            blocks[i] = child;
            blocks[i].position += new Vector3(0, 100, 0);
            i++;
        }
    }


    void Update()
    {
        if (cameraMoving)
        {
            MoveCamera();
        }
        else if (movingBlocks.Count != 0)
        {
            if (levelGenerating)
                BlocksFalling();
            else
                BlocksRising();
        }
    }


    private void MoveCamera()
    {
        Transform cam = Camera.main.transform;
        cam.position = Vector3.MoveTowards(cam.position, cameraPosition.position, cameraMoveSpeed * Time.deltaTime);

        if (cam.position.x == cameraPosition.position.x && cam.position.z == cameraPosition.position.z)
        {
            cameraMoving = false;
            StartCoroutine(PrepareBlocks());
        }
    }


    public void ClearMap()
    {
        levelGenerating = false;
        StartCoroutine(PrepareBlocks());
    }


    private IEnumerator PrepareBlocks()
    {
        for (int i = 0; i < blocks.Length; i++)
        {
            Transform x = blocks[i];
            int randomIndex = Random.Range(i, blocks.Length);
            blocks[i] = blocks[randomIndex];
            blocks[randomIndex] = x;
        }

        float fallRate;
        fallRate = Random.Range(minFallRate, maxFallRate);
        fallRate /= blocks.Length;
        if (!levelGenerating)
            fallRate /= 2f;

        for (int j = 0; j < blocks.Length; j++)
        {
            movingBlocks.Add(blocks[j]);
            yield return new WaitForSeconds(fallRate);
        }
    }


    private void BlocksFalling()
    {
        Transform b;  // Current block
        float y;  // Fall distance
        float c;  // Landing height
        for (int i = 0; i < movingBlocks.Count; i++)
        {
            b = movingBlocks[i];
            c = b.localScale.y / 2;
            y = Mathf.Clamp(b.position.y - (fallSpeed * Time.deltaTime), c, 1000);
            b.position = new Vector3(b.position.x, y, b.position.z);

            if (y <= c)
            {
                // Particles?
                movingBlocks.RemoveAt(i);

                if (GameManager.Instance.enemies.Count == 0)  // That was a block
                {
                    if (movingBlocks.Count == 0)  // If it was the last block
                        StartCoroutine(SpawnEnemies());
                }
                else  // That was not a block
                {
                    GameManager.Instance.playerTank.active = true;
                    blockLandSound.Play();

                    if (b.gameObject.CompareTag("Tank"))  // If it was a tank
                    {
                        b.gameObject.GetComponent<AITank>().TankLand();
                    }
                    else  // If it was a pickup
                    {
                        b.gameObject.GetComponent<Pickup>().landed = true;
                    }
                }
            }

        }
    }


    private void BlocksRising()
    {
        Transform b;  // Current block
        float y;  // Rise distance
        for (int i = 0; i < movingBlocks.Count; i++)
        {
            b = movingBlocks[i];
            y = b.position.y + (fallSpeed * 2.5f * Time.deltaTime);
            b.position = new Vector3(b.position.x, y, b.position.z);

            if (y >= 100)
            {
                movingBlocks.RemoveAt(i);

                if (movingBlocks.Count == 0)  // If it was the last block
                {
                    GameManager.Instance.SpawnMap();
                    Destroy(gameObject);
                }
            }
        }
    }


    private IEnumerator SpawnEnemies()
    {
        foreach (Transform spawn in objectSpawns)  // For each spawn point
        {
            if (Random.Range(0, 135) <= GameManager.Instance.difficulty)  // Spawn something
            {
                if (spawn.gameObject.name != "Spawn" && Random.Range(0, 100) <= 4)  // Is it a powerup
                    SpawnPowerup(spawn.position);
                else
                    SpawnEnemy(spawn.position);
            }
        }

        if (GameManager.Instance.enemies.Count == 0)
            SpawnEnemy(objectSpawns.Find("Spawn").position);

        for (int i = 0; i < GameManager.Instance.enemies.Count; i++)
        {
            movingBlocks.Add(GameManager.Instance.enemies[i].transform);
            yield return new WaitForSeconds(0.15f);
        }
    }


    private void SpawnEnemy(Vector3 position)
    {
        position.y += 100;

        GameObject tankToSpawn = enemies[Random.Range(0, GameManager.Instance.difficulty / 20)];
        GameObject newTank = Instantiate(tankToSpawn, position, transform.rotation);

        GameManager.Instance.enemies.Add(newTank);
    }


    private void SpawnPowerup(Vector3 position)
    {
        position.y += 100;

        GameObject newPickup = Instantiate(bulletPickup, position, transform.rotation);

        movingBlocks.Add(newPickup.transform);
    }
}
