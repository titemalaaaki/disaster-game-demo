using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChatBubble : MonoBehaviour
{
    public float writingSpeed; // Speed at which the text is written
    public TMP_Text textComponent; // Reference to the TextMeshPro component
    private string fullText; // The complete text to be written
    private string currentText = ""; // The text currently displayed
    private float timer = 0f; // Timer to control the writing speed
    private int currentIndex = 0; // Current index in the text string
    // Start is called before the first frame update

    public Transform player;
    public float offsety;

    public Vector3 newPos = new Vector3();
    void Start()
    {
        // Store the complete text
        fullText = textComponent.text;

        // Clear the text initially
        textComponent.text = "";
    }

    // Update is called once per frame
    void LateUpdate()
    {
        this.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward);
        
        this.transform.position = player.position + newPos;

        Init();
    }
    void Init()
    {
        Color color = textComponent.color;

        // Check if the current text is the same as the full text
        if (currentText == fullText)
        {
            // Writing effect complete, do something here if needed
            color.a -= Time.deltaTime * .5f;
            textComponent.color = color;
            return;
        }

        
        if(color.a < 0f)
        {
            textComponent.text = "";
            color.a = 1;
            textComponent.color = color;
        }
        textComponent.color = color;
        // Update the timer
        timer += Time.deltaTime;

        // Check if enough time has passed to write the next character
        if (timer >= writingSpeed)
        {
            // Reset the timer
            timer = 0f;

            // Add the next character to the current text
            currentText += fullText[currentIndex];

            // Update the text component
            textComponent.text = currentText;

            // Move to the next character in the text
            currentIndex++;
        }

        textComponent.enabled = true;
    }
    public void StartWritingEffect(string newText, float writeSpeed)
    {
        // Reset the current text and index
        writingSpeed = writeSpeed;
        textComponent.text = "";
        Color color = textComponent.color;
        color.a = 1;
        textComponent.color = color;
        fullText = newText;
        currentText = "";
        currentIndex = 0;

        // Reset the timer
        timer = 0f;
    }
}
