using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;

public class Typer : Subject
{
    private TMP_Text typedTextMesh;
    private int points;

    void Awake()
    {
        typedTextMesh = GetComponentInChildren<TMP_Text>();
    }
    void Start()
    {
        points = 0;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            removeLastLetter();
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            wordMatches();
        }

        addTextWithInput();
    }

    private void addTextWithInput()
    {
        if (Input.anyKeyDown && Regex.IsMatch(Input.inputString, @"^[a-zA-Z]+$"))
        {
            typedTextMesh.text += Input.inputString;
        }
    }
    private void removeLastLetter()
    {
        if (typedTextMesh.text.Length > 0)
        {
            typedTextMesh.text = typedTextMesh.text.Substring(0, (typedTextMesh.text.Length - 1));
        }
    }
    public void wordMatches()
    {
        Worder matchedWorder = getMatchingWorder(typedTextMesh.text);

        if (matchedWorder != null)
        {
            points++;
            typedTextMesh.text = "";

            matchedWorder.lostHealth(); // ✅ Notify only the matched worder
            NotifyObservers(points);    // ✅ Still notify others like score UI
        }
    }

    private Worder getMatchingWorder(string wordToCheck)
    {
        Worder[] worders = Object.FindObjectsByType<Worder>(FindObjectsSortMode.None);

        foreach (Worder w in worders)
        {
            if (w.life > 0 && w.body[w.life - 1] == wordToCheck)
            {
                return w;
            }
        }

        return null;
    }
}