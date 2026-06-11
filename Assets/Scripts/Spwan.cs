using UnityEngine;

public class Spwan : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject player;
    [SerializeField] float spawnInterval = 2f;
    int spawnCount = 0;
    int enemyCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnCount = 1;
        CreateEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        if( enemyCount < spawnCount)
        {
            CreateEnemy();
        }
    }
    void CreateEnemy()
    {
        Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, 0);
        var obj = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        var enemy = obj.GetComponent<Enemy>();
        enemy.player = player;
        enemy.spwan = this;
        enemyCount++;
    }
    public void EnemyDestoryed()
    {
        spawnCount++;
        enemyCount--;
    }
}
