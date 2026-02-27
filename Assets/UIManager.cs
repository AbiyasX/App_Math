using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Stats")]
    public float Hp = 100;
    public float score = 0;

    [Header("Text UI")]
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI scoreText;

    public GameObject gameOver;

    bool isGameOver = false;

    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (isGameOver) return;

        score += Time.deltaTime * 10f;

        UpdateUI();
    }

    void UpdateUI()
    {
        hpText.text = "HP: " + Hp;
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }

    public void TakeDamage(float amount)
    {
        Hp -= amount;

        UpdateUI();

        if (Hp <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameOver.SetActive(true);   
        isGameOver = true;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
}