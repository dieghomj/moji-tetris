using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using System.IO;
using System.Text.RegularExpressions;


public class GameManager : MonoBehaviour
{

    public GameObject textInputObject;
    public GameObject textTargetObject;
    public GameObject lettersCage;

    [Header("HUD Text Objects")]
    [SerializeField] private TMP_Text timeHudText;
    [SerializeField] private TMP_Text scoreHudText;
    [SerializeField] private TMP_Text streakHudText;
    [SerializeField] private TMP_Text pileHudText;
    [SerializeField] private TMP_Text wordsHudText;
    [SerializeField] private TMP_Text gameStateHudText;

    [SerializeField] private int maxWrongLettersOnScreen = 20;
    [SerializeField] private int baseWordLength = 4;
    [SerializeField] private int maxWordLength = 9;
    [SerializeField] private float startingWordTime = 8f;
    [SerializeField] private float minWordTime = 3.5f;
    [SerializeField] private float wordTimeDecreasePerWord = 0.15f;
    [SerializeField] private int blocksClearedPerWord = 2;

    private List<GameObject> spawnedLetters = new List<GameObject>();

    private System.Random random = new System.Random();
    private List<string> wordList = new List<string>();
    private string m_Text = "hello";

    private TextInput textInput;
    private TMP_Text targetText;
    private TMP_Text inputText;

    private int score = 0;
    private int streak = 0;
    private int wordsCompleted = 0;
    private float wordTimeRemaining = 0f;
    private bool gameOver = false;

    //public GameObject toSpawn;

    // Start is called before the first frame update
    void Start()
    {
        textInput = textInputObject.GetComponent<TextInput>();
        targetText = textTargetObject.GetComponent<TMP_Text>();
        inputText = textInputObject.GetComponent<TMP_Text>();

        string[] lines = File.ReadAllLines("Assets\\Text\\words.csv");
        foreach (string line in lines)
        {
            string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = values[i].Trim('"');
                if (values[i].Length >= baseWordLength)
                {
                    wordList.Add(values[i]);
                }
            }
        }

        if (wordList.Count == 0)
        {
            Debug.LogError("No words loaded from Assets\\Text\\words.csv");
            enabled = false;
            return;
        }

        NextWord();
        UpdateHud();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            return;
        }

        CleanupSpawnedLetters();

        wordTimeRemaining -= Time.deltaTime;
        if (wordTimeRemaining <= 0f)
        {
            OnWordTimedOut();
        }

        if (textInput.isCompleted())
        {
            OnWordCompleted();
        }

        if (textInput.isLetterWrong)
        {
            char wrongLetter = textInput.GetWrongLetter();
            OnWrongLetter(wrongLetter);
            textInput.isLetterWrong = false;
        }

        UpdateHud();
    }

    void OnWrongLetter(char wrongLetter)
    {
        GameObject toSpawn = lettersCage.GetComponentInChildren<BasicSpawn>().SpawnWrongLetter(wrongLetter);
        if (toSpawn != null)
        {
            spawnedLetters.Add(toSpawn);
        }

        streak = 0;
        score = Mathf.Max(0, score - 1);
        CheckGameOver();
    }

    void OnWordCompleted()
    {
        wordsCompleted++;
        streak++;
        score += 10 + (streak * 2);
        ClearSpawnedLetters(blocksClearedPerWord + streak / 3);
        NextWord();
    }

    void OnWordTimedOut()
    {
        streak = 0;

        string remainingLetters = textInput != null ? textInput.GetRemainingUntypedText() : m_Text;

        if (string.IsNullOrEmpty(remainingLetters))
        {
            remainingLetters = m_Text;
        }

        foreach (char penaltyLetter in remainingLetters)
        {
            OnWrongLetter(penaltyLetter);
        }

        if (!gameOver)
        {
            NextWord();
        }
    }

    private void NextWord()
    {
        int wordLength = Mathf.Clamp(baseWordLength + (wordsCompleted / 3), baseWordLength, maxWordLength);
        m_Text = GetRandomWord(wordLength);
        targetText.text = m_Text;
        textInput.targetWord = m_Text;

        if (inputText != null)
        {
            inputText.text = "";
        }

        float maxTimeThisWord = Mathf.Max(minWordTime, startingWordTime - (wordsCompleted * wordTimeDecreasePerWord));
        wordTimeRemaining = maxTimeThisWord;
    }

    private void CheckGameOver()
    {
        CleanupSpawnedLetters();
        if (spawnedLetters.Count >= maxWrongLettersOnScreen)
        {
            gameOver = true;
            Debug.Log("Game Over: Too many wrong letters on screen.");
            UpdateHud();
        }
    }

    private void ClearSpawnedLetters(int amount)
    {
        CleanupSpawnedLetters();
        int clearCount = Mathf.Min(amount, spawnedLetters.Count);
        for (int i = 0; i < clearCount; i++)
        {
            int lastIndex = spawnedLetters.Count - 1;
            GameObject letter = spawnedLetters[lastIndex];
            spawnedLetters.RemoveAt(lastIndex);
            if (letter != null)
            {
                Destroy(letter);
            }
        }
    }

    private void CleanupSpawnedLetters()
    {
        for (int i = spawnedLetters.Count - 1; i >= 0; i--)
        {
            if (spawnedLetters[i] == null)
            {
                spawnedLetters.RemoveAt(i);
            }
        }
    }

    private void UpdateHud()
    {
        if (timeHudText != null)
        {
            timeHudText.text = gameOver ? "Time: --" : "Time: " + wordTimeRemaining.ToString("0.0");
        }

        if (scoreHudText != null)
        {
            scoreHudText.text = "Score: " + score;
        }

        if (streakHudText != null)
        {
            streakHudText.text = "Streak: " + streak;
        }

        if (pileHudText != null)
        {
            pileHudText.text = "Pile: " + spawnedLetters.Count + "/" + maxWrongLettersOnScreen;
        }

        if (wordsHudText != null)
        {
            wordsHudText.text = "Words: " + wordsCompleted;
        }

        if (gameStateHudText != null)
        {
            gameStateHudText.text = gameOver ? "Game Over" : "";
        }
    }

    private string GetRandomWord(int wordLength)
    {

        List<string> filteredWords = wordList.Where(word => word.Length == wordLength).ToList();
        if (filteredWords.Count == 0)
        {
            Debug.LogError("No words of length " + wordLength + " found in the word list.");
            return "error";
        }
        int index = random.Next(filteredWords.Count);
        return filteredWords[index];


    }
}
