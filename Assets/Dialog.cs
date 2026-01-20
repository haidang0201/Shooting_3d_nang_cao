using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
    //UI
    [SerializeField] private GameObject dialogCanvas;

    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogText;
    //[SerializeField] private Image poraImage;


    //Dialog Content
    [SerializeField] private string[] speaker;
    //[SerializeField] private Sprite[] pora;

    [SerializeField]
    [TextArea]
    private string[] dialogWord;

    bool dialogActivated;

    int step;
    //button

    GameObject[] optionsButton;
    TMP_Text[] optionsButtonText;
    GameObject optionPanel;

    void Start()
    {
        optionsButton = GameObject.FindGameObjectsWithTag("OptionButton");
        optionPanel = GameObject.Find("OptionPanel");
        optionPanel.SetActive(false);


        optionsButtonText = new TMP_Text[optionsButton.Length];

        for (int i = 0; i < optionsButton.Length; i++)
        {
            optionsButtonText[i] = optionsButton[i].GetComponentInChildren<TMP_Text>();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G) && dialogActivated == true)
        {
            if (step >= speaker.Length)
            {
                dialogCanvas.SetActive(false);
                step = 0;
            }
            else
            {
                dialogCanvas.SetActive(true);
                speakerText.text = speaker[step];
                dialogText.text = dialogWord[step];
               // poraImage.sprite = pora[step];
                step += 1;
            }
           

        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            dialogActivated = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        dialogActivated = false;
        dialogCanvas.SetActive(false);

    }

}
