using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[Serializable]
public class RevealStep
{
    public int clickThreshold;
    public GameObject target;
}

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    [Header("SpawnThings")]
    [SerializeField] private List<RevealStep> revealSteps = new List<RevealStep>();

    [Header("End")]
    [SerializeField] private int winClickCount = 100;
    [SerializeField] private GameObject winScreen;
    
    public GameObject WelcomeScreen;

    public Button ByeByeButton;
    public int ClickCount { get; private set; }
    public event Action<int> OnClickCountChanged;

    private readonly HashSet<int> triggeredThresholds = new HashSet<int>();


    public GameObject RoomSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        foreach (var step in revealSteps)
        {
            if (step.target != null) step.target.SetActive(false);
        }
        if (winScreen != null) winScreen.SetActive(false);
    }
    public void Welcome()
    {
        WelcomeScreen.SetActive(false);
        RoomSound.SetActive(true);
    }

    public void RegisterClick()
    {
        if (ClickCount >= winClickCount) return;

        ClickCount++;
        OnClickCountChanged?.Invoke(ClickCount);

        foreach (var step in revealSteps)
        {
            if (ClickCount >= step.clickThreshold && !triggeredThresholds.Contains(step.clickThreshold))
            {
                triggeredThresholds.Add(step.clickThreshold);
                if (step.target != null) step.target.SetActive(true);
            }
        }

        if (ClickCount >= winClickCount && winScreen != null)
        {
            ByeByeButton.interactable = false;
            StartCoroutine(DisableButtonRoutine());
            winScreen.SetActive(true);
        }
    }
    IEnumerator DisableButtonRoutine()
    { 
        yield return new WaitForSeconds(5f); 
        ByeByeButton.interactable = true;
    }
    public void ByeBye()
    {
        if (ByeByeButton != null && !ByeByeButton.interactable) return;
        SceneManager.LoadScene(0);
    }

}
