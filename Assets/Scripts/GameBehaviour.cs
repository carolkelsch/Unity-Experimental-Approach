using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameBehaviour : MonoBehaviour
{
    private TMP_Text text_time;
    private Transform collectibles;
    private GameObject player;
    private Canvas canvas;
    public static bool isCollectibleHit = false;
    private static bool isTestMode = false;
    private int index = 0;
    private float time_s = 0;
    private float time_e = 0;
    private float time_diff = 0;
    private int n_collectibles = 12;
    public int collectibles_left = 0;

    // Start is called before the first frame update
    void Start()
    {
        collectibles = transform.Find("Collectibles");
        player = transform.Find("Player").gameObject;
        canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        text_time = canvas.transform.Find("text_time").gameObject.GetComponent <TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isCollectibleHit)
        {
            isCollectibleHit = false;
            // next collectible
            index += 1;
            if (isTestMode && index > 3)
            {
                // finish test
                time_e = Time.time;
                time_diff = time_e - time_s;
                Debug.Log("Execution time = " + time_diff);
                text_time.text = string.Format("Elapsed time = {0:00}", time_diff);
                text_time.gameObject.SetActive(true);
                RestartGame();
            }

            if (index >= n_collectibles)
            {
                // finish game
                time_e = Time.time;
                time_diff = time_e - time_s;
                Debug.Log("Execution time = " + time_diff);
                text_time.text = string.Format("Elapsed time = {0:00}", time_diff);
                text_time.gameObject.SetActive(true);
                RestartGame();
            }
            else
            {
                collectibles.GetChild(index).gameObject.SetActive(true);
            }
        }
        collectibles_left = n_collectibles - index;
    }

    public void RestartGame()
    {
        index = 0;
        for (int i = 0; i < n_collectibles; i++)
        {
            collectibles.GetChild(i).gameObject.SetActive(false);
        }
        player.GetComponent<BallBehaviour>().enabled = false;
        player.transform.position = new Vector3(0, 0.5f, 0);
        canvas.transform.Find("StartMenu").gameObject.SetActive(true);
    }

    public void StartGame()
    {
        index = 0;
        isTestMode = true;
        for (int i = 1; i < n_collectibles; i++)
        {
            collectibles.GetChild(i).gameObject.SetActive(false);
        }
        collectibles.GetChild(index).gameObject.SetActive(true);
        player.GetComponent<BallBehaviour>().enabled = true;
        player.GetComponent<BallBehaviour>().useKeys = true;
        player.GetComponent<BallBehaviour>().useHands = true;
        player.transform.position = new Vector3(0, 0.5f, 0);
        canvas.transform.Find("StartMenu").gameObject.SetActive(false);
        text_time.gameObject.SetActive(false);
    }

    public void StartGameKeys()
    {
        index = 0;
        isTestMode = false;
        for (int i = 1; i < n_collectibles; i++)
        {
            collectibles.GetChild(i).gameObject.SetActive(false);
        }
        collectibles.GetChild(index).gameObject.SetActive(true);
        player.GetComponent<BallBehaviour>().enabled = true;
        player.GetComponent<BallBehaviour>().useKeys = true;
        player.transform.position = new Vector3(0, 0.5f, 0);
        canvas.transform.Find("StartMenu").gameObject.SetActive(false);
        text_time.gameObject.SetActive(false);
        time_s = Time.time;
    }

    public void StartGameHands()
    {
        index = 0;
        isTestMode = false;
        for (int i = 1; i < n_collectibles; i++)
        {
            collectibles.GetChild(i).gameObject.SetActive(false);
        }
        collectibles.GetChild(index).gameObject.SetActive(true);
        player.GetComponent<BallBehaviour>().enabled = true;
        player.GetComponent<BallBehaviour>().useHands = true;
        player.transform.position = new Vector3(0, 0.5f, 0);
        canvas.transform.Find("StartMenu").gameObject.SetActive(false);
        text_time.gameObject.SetActive(false);
        time_s = Time.time;
    }
}
    