using UnityEngine;
using UnityEngine.UI;
using TMPro;
using R3;
using Unity.VisualScripting;
using System.Collections;
//using R3.Triggers;


public class LifeGauge : MonoBehaviour
{
    [SerializeField] Player player = null;
    [SerializeField] Enemy enemy = null;
    [SerializeField] Image gaugeImage;
    [SerializeField] TextMeshProUGUI lifeText;
    [SerializeField] TextMeshProUGUI maxLifeText;

    [SerializeField] GameObject gameOverPanel = null;


    bool isDeaded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(player != null)
        {
            // ライフの最大値
            maxLifeText.text = player.MaxLife.ToString();
            lifeText.text = player.MaxLife.ToString();
            gaugeImage.fillAmount = player.MaxLife;
        }
        if (enemy != null)
        {
            // 敵のライフの最大値
            maxLifeText.text = enemy.MaxLife.ToString();
            lifeText.text = enemy.MaxLife.ToString();
            gaugeImage.fillAmount = enemy.MaxLife;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(player != null) {
            // ライフの現在値
            lifeText.text = player.life.Value.ToString();
            gaugeImage.fillAmount = player.life.Value / player.MaxLife;
            if (!isDeaded && gaugeImage.fillAmount <= 0)
            {
                isDeaded = true;
                player.Die();
                Debug.Log("Game Over");
                StartCoroutine(GameOver());
            }
        }
        if(enemy != null)
        {
            // 敵のライフの現在値
            lifeText.text = enemy.life.Value.ToString();
            gaugeImage.fillAmount = enemy.life.Value / enemy.MaxLife;
            if(gaugeImage.fillAmount <= 0)
            {
                Destroy(enemy.gameObject);
            }
        }

    }
    IEnumerator GameOver()
    {
        // 死亡処理
        yield return new WaitForSeconds(1.5f);
        // ゲームオーバー画面に遷移するなどの処理をここに追加
        Time.timeScale = 0f;
        if(gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }
}