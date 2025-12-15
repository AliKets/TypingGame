using TMPro;
using UnityEngine;

public class Worder : Subject
{
    private TextMeshPro printedTextMesh;
    [SerializeField] private int maxLife;
    [SerializeField] private float speed;
    [SerializeField] private Bank bank;
    private Typer typer;
    public int life { get; private set; }
    public string[] body { get; private set; }

    void Awake()
    {
        printedTextMesh = GetComponentInChildren<TextMeshPro>();
        typer = GameObject.FindGameObjectWithTag("Typer").GetComponent<Typer>();

        life = maxLife;
        body = new string[life];

        bank.addWordsToWords();
        prepBody();
        printedTextMesh.text = getCurrentWord();
    }
    void Update()
    {
        if (printedTextMesh != null)
        {
            // Get the world position and convert to screen space
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);

            // Slowly move the text down over time
            printedTextMesh.transform.position += speed * Time.deltaTime * Vector3.down;
        }
    }

    public void prepBody()
    {
        for (int i = 0; i < life; i++)
        {
            body[i] = bank.sendRandomLine();
        }
    }
    public string getCurrentWord()
    {
        if (life > 0)
            return body[life - 1];
        return "";
    }
    public void lostHealth()
    {
        if (life > 0)
        {
            life--;
            getCurrentWord();
            NotifyObservers(life);
        }
    }
    public void OnDeath()
    {
        Destroy(this.gameObject);
    }
}
