using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [HideInInspector] public int difficulty;
    [HideInInspector] public int score = 0;
    [HideInInspector] public List<GameObject> enemies;

    public PlayerTank playerTank;
    public GameObject currentMap;

    [SerializeField] private GameObject[] maps;
    [SerializeField] private Animator scoreAnim;


    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;
    }


    void Start()
    {
        SpawnMap();
        difficulty = 15;
        score = 0;
        playerTank.active = false;
        Cursor.visible = false;
    }


    public void EnemyTankDestroyed(GameObject tank)
    {
        tank.GetComponent<AITank>().DestroyTank();
        enemies.Remove(tank);
        Mathf.Clamp(difficulty = difficulty + 5, 0, 100);
        score++;
        scoreAnim.gameObject.GetComponent<TMP_Text>().text = score.ToString();

        if (enemies.Count <= 0)
            StartCoroutine(MapClear());
        else
            scoreAnim.SetTrigger("IncreaseScore");
    }


    public void PlayerTankDestroyed(GameObject tank)
    {
        if (playerTank.active)
        {
            playerTank.destroyParticles.SetActive(true);
            playerTank.gameObject.SetActive(false);
            StartCoroutine(EndGame());
        }
    }


    private IEnumerator EndGame()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(0);
    }


    private IEnumerator MapClear()
    {
        playerTank.active = false;
        score += 5;
        scoreAnim.gameObject.GetComponent<TMP_Text>().text = score.ToString();
        scoreAnim.SetTrigger("IncreaseScore");
        yield return new WaitForSeconds(2);
        currentMap.GetComponent<MapGeneration>().ClearMap();
    }


    public void SpawnMap()
    {
        GameObject chosenMap = maps[Random.Range(0, maps.Length)];
        currentMap = Instantiate(chosenMap, playerTank.transform.position, Quaternion.identity);
    }
}
