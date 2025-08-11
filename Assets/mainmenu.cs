using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class mainmenu : MonoBehaviour
{ 
    // Start is called before the first frame update
    public void PlayGame()
    {
        SceneManager.LoadScene("vedbeg");

    }
    public void zen()
    {
        SceneManager.LoadScene("zenario");

    }
    public void men()
    {
        SceneManager.LoadScene("mainmenu");

    }
    public void QuitGame()
    {
        Application.Quit();

    }

    public void sceneone()
    {
        SceneManager.LoadScene("tutorial_level");

    }
    public void scenelevel1()
    {
        SceneManager.LoadScene("level2");

    }
  
    public void sceneafterfight()
    {
        SceneManager.LoadScene("ending");

    }

    public void Multi()
    {
        SceneManager.LoadScene("Multi");

    }
}
