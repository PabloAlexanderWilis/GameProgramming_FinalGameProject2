using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance; //singleton for global access

    public TextMeshProUGUI TxtScore;

    private int totalScore;
    public int distanceMultiplier = 1;

    private Transform player;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keep this if managers need to persist
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (player != null)
        {
            UpdateScore();
        }
    }

    public void UpdateScore()
    {
        totalScore = Mathf.FloorToInt(player.position.z * distanceMultiplier);
        if (TxtScore != null)
        {
            TxtScore.text = totalScore.ToString();
        }
    }

    // Enhanced reset method
    public void ResetScore()
    {
        totalScore = 0;
        if (TxtScore != null)
        {
            TxtScore.text = "0";
        }
    }

    // Helper method
    public int GetCurrentScore()
    {
        return totalScore;
    }

    // Method to force reset everything
    public void ForceReset()
    {
        ResetScore();
    }
}