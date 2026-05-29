using UnityEngine;
using UnityEngine.UI;
using TMPro;
using R3;
using Unity.VisualScripting;
//using R3.Triggers;


public class LifeGauge : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Image gaugeImage;
    [SerializeField] TextMeshProUGUI lifeText;
    [SerializeField] TextMeshProUGUI maxLifeText;


    bool isDeaded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ライフの最大値
        maxLifeText.text = player.MaxLife.ToString();
        lifeText.text = player.MaxLife.ToString();
        gaugeImage.fillAmount = player.MaxLife;
    }

    // Update is called once per frame
    void Update()
    {
        // ライフの現在値
        lifeText.text = player.life.Value.ToString();
        gaugeImage.fillAmount = player.life.Value / player.MaxLife;
        if (!isDeaded && gaugeImage.fillAmount <= 0)
        {
            isDeaded = true;
            player.Die();
            Debug.Log("Game Over");
        }
    }
}