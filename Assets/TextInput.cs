using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Util;

public class TextInput : MonoBehaviour
{

    public bool isCompleted() => m_isCompleted; // Whether the target word has been completely typed
    public bool isLetterWrong
    {
        get => m_isLetterWrong;
        set => m_isLetterWrong = value;
    }

    public char GetWrongLetter() => m_wrongLetter; // The last wrong letter typed

    public string GetRemainingUntypedText()
    {
        if (string.IsNullOrEmpty(m_Text) || m_Position >= m_Text.Length)
        {
            return string.Empty;
        }

        return m_Text.Substring(m_Position);
    }

    public string targetWord            // The target word to be typed
    {
        get => m_Text;
        set
        {
            m_Text = value;
            m_Position = 0;
            m_isCompleted = false;
        }
    }

    private char m_CurrLetter => targetWord[m_Position];    // Current character to be typed
    private int m_Position = 0;                             // Current position in the target word
    
    private string m_Text = "hello";                        // The target word to be typed
    
    private Keyboard keyboard;                              // Reference to the keyboard
    private TMP_Text textComponent;                         // Reference to the TextMeshPro component
    private bool m_isCompleted = false;                             // Whether the target word has been completely typed
    private bool m_isLetterWrong = false;                       // Whether the last typed letter was wrong
    private char m_wrongLetter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComponent = GetComponent<TMP_Text>();
        textComponent.text = "";
        keyboard = Keyboard.current;
        keyboard.onTextInput += OnTextInput;
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTextInput(char character)
    {
        Debug.Log("Expected letter: " + m_CurrLetter);

        m_isLetterWrong = false;

        if ((character < 'a' || character > 'z') && (character < 'A' || character > 'Z'))
        {
            return;
        }

        if (character != m_CurrLetter)
        {
            //Send signal for wrong character
            m_isLetterWrong = true;
            m_wrongLetter = character;
            Debug.Log("Wrong character typed: " + character + ", expected: " + m_CurrLetter);
            return;
        }

        textComponent.text += character;
        m_Position++;

        if (m_Position >= m_Text.Length)
        {
            m_isCompleted = true;
            Debug.Log("Word complete");
            textComponent.text = "";
            m_Position = 0;
            return;
        }

        Debug.Log("Character typed: " + character);
        return;

    }

    private void CheckCharacter(char character)
    {
    

    }

}
