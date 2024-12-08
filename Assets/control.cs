using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class control : MonoBehaviour
{
    public Button button1;
    public Button button2;
    public string scene1;
    public string scene2;

    void Start()
    {
        button1.onClick.AddListener(TaskOnClick1);
        button2.onClick.AddListener(TaskOnClick2);
        //SceneManager.LoadScene("Location-basedGame");
    }

    void TaskOnClick1()
    {
        //Output this to console when Button1 or Button3 is clicked
        Debug.Log("You have clicked the button!");
        SceneManager.LoadScene(scene1);

    }

    void TaskOnClick2()
    {
        //Output this to console when Button1 or Button3 is clicked
        Debug.Log("You have clicked the button!");
        SceneManager.LoadScene(scene2);

    }
}
