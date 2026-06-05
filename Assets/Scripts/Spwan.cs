using UnityEngine;

public class Spwan : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject player;
    [SerializeField] float spawnInterval = 2f;
    int enemyCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnInterval > 0)
        {
            spawnInterval -= Time.deltaTime;
        }
        else if(spawnInterval < 0 && enemyCount < 5)
        {
            CreateEnemy();
        }
    }
    void CreateEnemy()
    {
        Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, 0);
        var obj = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        obj.GetComponent<Enemy>().player = player;
        spawnInterval = 2f;
        enemyCount++;
    }
}
