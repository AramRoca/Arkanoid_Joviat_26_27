using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI score_LBL;
    public GameObject win;
    public GameObject ball;
    public int numLifes = 3;
    public TextMeshProUGUI numLifesText;
    public GameObject panelLose;

    private float score = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int brick = 0;

    void Start()
    {
        win.SetActive(false);
        panelLose.SetActive(false);
        numLifesText.text = "lifes: " + numLifes;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void addScore()
    {
        score += 1;
        score_LBL.text = "Score: " + ""+score;
        brick -= 1;
        victory();

    }

    private void victory()
    {
        if (brick == 0)
        {
            win.SetActive(true);
            ball.SetActive(false);


        }

    }

    public void restart()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void lifeManager()
    {
        numLifes -= 1;
        numLifesText.text = "lifes: " + numLifes;
        if(numLifes <= 0)
        {
            panelLose.SetActive(true);
            ball.SetActive(false);
        }
    }

    public void bricksLeft(int a)
    {
        brick = a;
        Debug.Log(a);
    }

}
