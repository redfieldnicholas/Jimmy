using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameWelcome : MonoBehaviour
{
    public GameObject WelcomeScreen;
    public GameObject RoomSound;
    public void Welcome()
    {
        WelcomeScreen.SetActive(false);
        RoomSound.SetActive(true);
    }
    public void ByeBye()
    {
        SceneManager.LoadScene(0);
    }
}
