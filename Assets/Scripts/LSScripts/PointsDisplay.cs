using TMPro;
using UnityEngine;

public class PointsDisplay : MonoBehaviour, IObserver
{
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private Subject typer;

    private void OnEnable()
    {
        typer.AddObserver(this);
        pointsText.text = $"Points: 0";
    }
    private void OnDisable()
    {
        typer.RemoveObserver(this);
    }
    public void OnNotify(int value)
    {
        pointsText.text = $"Points: {value}";
    }
}
