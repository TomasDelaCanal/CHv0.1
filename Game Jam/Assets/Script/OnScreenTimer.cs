using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class OnScreenTimer : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    public int secondsLeft = 60;
    public bool takingAway = false;
    public GameObject gameOver;


    public int newFontSize;
    public Color newColor;




    void Start()
    {
        textDisplay.GetComponent<TextMeshProUGUI>().text = "Time Left: 00:" + secondsLeft;

    }

    private void Update()
    {
       

        if (takingAway == false && secondsLeft > 0)
        {
            StartCoroutine(TimerTake());
          
        }

        if (secondsLeft == 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            gameOver.SetActive(true);
            Time.timeScale = 0f;

        }
    }

    IEnumerator TimerTake()
    {
        takingAway = true;
        yield return new WaitForSeconds(1);
        secondsLeft -= 1;

        if (secondsLeft < 30)
        {
            ChangeTextColorYellow();
        }
        if (secondsLeft < 15)
        {
            ChangeTextColorRed();
        }

        if (secondsLeft < 10)
        {
            textDisplay.GetComponent<TextMeshProUGUI>().text = "Time Left: 00:0" + secondsLeft;
        }
        else
        {
            textDisplay.GetComponent<TextMeshProUGUI>().text = "Time Left: 00:" + secondsLeft;
        }
        takingAway = false;
    }


    public void ChangeTextColorRed()
    {
        textDisplay.GetComponent<TextMeshProUGUI>().color = Color.red;
    }
    public void ChangeTextColorYellow()
    {
        textDisplay.GetComponent<TextMeshProUGUI>().color = Color.yellow;
    }

}
