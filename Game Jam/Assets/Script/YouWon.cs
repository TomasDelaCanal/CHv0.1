using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class YouWon : MonoBehaviour
{
    public GameObject youWon;
   


    public TextMeshProUGUI textDisplay;
    public int startingSeconds = 0;
    public bool addingSeconds;

    void Start()
    {
        startingSeconds = 0;

    }


    private void Update()
    {
        if (addingSeconds == false)
        {
            StartCoroutine(Counter());
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
           
           
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            youWon.SetActive(true);
            Time.timeScale = 0f;


        }

    }

    IEnumerator Counter()
    {
        addingSeconds = true;
        yield return new WaitForSeconds(1);
        startingSeconds += 1;
        textDisplay.GetComponent<TextMeshProUGUI>().text = "IN: 00:" + startingSeconds;
        addingSeconds = false;




    }


}

    /*   public void HighScore()
       {


               PlayerPrefs.SetInt("HighScore", yourFinalscore);
               Debug.Log(highScore);
               if (yourFinalscore < PlayerPrefs.GetInt("HighScore", 60))
               {
                   PlayerPrefs.SetInt("HighScore", yourFinalscore);
                   highScore.text = yourFinalscore.ToString();
               }

    IEnumerator Counter()
    {
        addingSeconds = true;
        yield return new WaitForSeconds(1);
        startingSeconds += 1;
        Debug.Log(startingSeconds);
        textDisplay.GetComponent<TextMeshProUGUI>().text = "YOU WON IN: 00:" + startingSeconds;
        addingSeconds = false;
    



    }
       }

       private void Puntaje()
       {
           highScore.GetComponent<TextMeshProUGUI>().text = "HighScore: 00:" + yourFinalscore;
       }

       private void ResetHighScore()
       {
           PlayerPrefs.DeleteKey("HighScore");
       }*/

