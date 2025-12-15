using System.Collections.Generic;
using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "Bank", menuName = "Word Bank")]
public class Bank : ScriptableObject
{
    private List<int> usedLines;
    private int currLine = 0;
    private string[] words { get; set; }
    private string filePath { get; set; }
    [SerializeField] private TextAsset file;

    void Awake()
    {
        filePath = Path.Combine(Application.dataPath, file.name + ".txt"); // or correct extension
        usedLines = new();
    }
    public void addWordsToWords()
    {
        if (file == null)
        {
            Debug.LogError("TextAsset file is not assigned!");
            return;
        }

        words = file.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
    }
    public string sendNextWord()
    {
        currLine++;
        return words[currLine];
    }
    public string sendRandomLine()
    {
        do
        {
            currLine = Random.Range(0, words.Length);
        }
        while (usedLines.Contains(currLine));

        usedLines.Add(currLine);
        return words[currLine];
    }
}
