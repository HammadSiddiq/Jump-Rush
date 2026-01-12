using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int score;
    public Transform spawnPoint;
    public GameObject obstacle;
    public float waitTime;
    public TextMeshProUGUI scoreText;
    public GameObject playButton;
    public GameObject player;
    public AudioSource backgroundSound;
    public float coinWaitTime;
    public GameObject coin;
    public Transform coinSpawnPoint;

    void Awake()
    {
        backgroundSound.Play();
    }

    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            waitTime = Random.Range(0.5f, 2);

            yield return new WaitForSeconds(waitTime);

            Instantiate(obstacle, spawnPoint.position, Quaternion.identity);
        }
    }

    IEnumerator SpawnCoins()
    {
        while (true)
        {
            coinWaitTime = Random.Range(0.8f, 2.3f);

            yield return new WaitForSeconds(coinWaitTime);

            Instantiate(coin, coinSpawnPoint.position, Quaternion.identity);
        }
    }

    void ScoreUp()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void GameStart()
    {
        
        playButton.SetActive(false);
        player.SetActive(true);

        StartCoroutine("SpawnObstacles");
        StartCoroutine("SpawnCoins");
        InvokeRepeating("ScoreUp", 2f, 1f);
    }
}