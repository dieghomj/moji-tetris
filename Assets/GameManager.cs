using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static Util;


public class GameManager : MonoBehaviour
{
    
    public GameObject textInputObject;
    public GameObject textTargetObject;
    public GameObject lettersCage;
    public GameObject timerObject;

    private List<GameObject> spawnedLetters = new List<GameObject>();

    private string m_Text = "hello";                        // The target word to be typed
    private bool m_LetterSpawned = false;

    //public GameObject toSpawn;

    // Start is called before the first frame update
    void Start()
    {
        //toSpawn = Resources.Load("Resources/cube") as GameObject;
        textTargetObject.GetComponent<TMP_Text>().text = m_Text;
        textInputObject.GetComponent<TextInput>().targetWord = m_Text;
    }

    // Update is called once per frame
    void Update()
    {
        if (textInputObject.GetComponent<TextInput>().isCompleted())
        {
            OnWordCompleted();
        }

        if(textInputObject.GetComponent<TextInput>().isLetterWrong)
        {
            char wrongLetter = textInputObject.GetComponent<TextInput>().GetWrongLetter(); 
            OnWrongLetter(wrongLetter); // Placeholder letter
            textInputObject.GetComponent<TextInput>().isLetterWrong = false;
        }
    }

    void OnWrongLetter(char wrongLetter)
    {
        GameObject toSpawn = lettersCage.GetComponentInChildren<BasicSpawn>().SpawnWrongLetter(wrongLetter);
        spawnedLetters.Add(toSpawn);
        Debug.Log("Wrong letter");
    }

    void OnWordCompleted()
    {
        Debug.Log("Word completed");
        NextWord();
    }

    private void NextWord()
    {
        m_Text = GetRandomWord(5);
        textTargetObject.GetComponent<TMP_Text>().text = m_Text;
        textInputObject.GetComponent<TextInput>().targetWord = m_Text;
    }

    private string GetRandomWord(int v)
    {
        return "apple";
    }
}