using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class UI : MonoBehaviour
{
    private GameObject key1;
    private GameObject key2;
    private GameObject key3;
    private PlayerMove playerMove;
    public TextMeshProUGUI scoreText;
    public GameObject gameplayUI;
    public GameObject endScreenUI;
    public TextMeshProUGUI loseText;
    public TextMeshProUGUI winText;
    private SFX sfx;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sfx = GameObject.Find("SFX").GetComponent<SFX>();
        gameplayUI.SetActive(true);
        endScreenUI.SetActive(false);
        playerMove = GameObject.Find("Player").GetComponent<PlayerMove>();
        key1 = GameObject.Find("Key 1");
        key2 = GameObject.Find("Key 2");
        key3 = GameObject.Find("Key 3");
        key1.gameObject.SetActive(false);
        key2.gameObject.SetActive(false);
        key3.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0)
        {
            gameplayUI.SetActive(false);
            endScreenUI.SetActive(true);
        }
        if(Time.timeScale == 0 && playerMove.win == true)
        {
            GameWin();
            sfx.win();
        }
        if (Time.timeScale == 0 && playerMove.health <= 0)
        {
            GameOver();
            sfx.lose();
        }
        scoreText.text = "Kills: " + playerMove.score.ToString();
        if (playerMove.keyCount == 1)
        {
            key1.gameObject.SetActive(true);
        }
        else if (playerMove.keyCount == 2)
        {
            key2.gameObject.SetActive(true);
        }
        else if (playerMove.keyCount == 3)
        {
            key3.gameObject.SetActive(true);
        }
        else if (playerMove.keyCount == 0)
        {
            key1.gameObject.SetActive(false);
            key2.gameObject.SetActive(false);
            key3.gameObject.SetActive(false);
        }
    }
    public void GameOver()
    {
        loseText.gameObject.SetActive(true);
        winText.gameObject.SetActive(false);
        sfx.lose();
    }
    public void GameWin()
    {
        winText.gameObject.SetActive(true);
        loseText.gameObject.SetActive(false);
        sfx.win();
    }
}
