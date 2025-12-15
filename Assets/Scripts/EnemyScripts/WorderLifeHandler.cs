using TMPro;
using UnityEngine;

public class WorderLifeHandler : MonoBehaviour, IObserver
{
    private TextMeshPro wordText;
    private Worder worder;

    void Awake()
    {
        worder = GetComponentInParent<Worder>();
        wordText = GetComponentInParent<TextMeshPro>();
    }

    private void OnEnable()
    {
        worder.AddObserver(this);
    }
    private void OnDisable()
    {
        worder.RemoveObserver(this);
    }
    public void OnNotify(int value)
    {
        if (worder == null) return;
        
        if (value > 0)
            wordText.text = worder.getCurrentWord();
        else
        {
            worder.OnDeath();
        }
    }
}