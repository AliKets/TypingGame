using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Subject : MonoBehaviour
{
    private List<IObserver> observers = new List<IObserver>();

    public void AddObserver(IObserver obs)
    {
        observers.Add(obs);
    }
    public void RemoveObserver(IObserver obs)
    {
        observers.Remove(obs);
    }
    public void NotifyObservers(int value)
    {
        foreach (var obs in observers.ToArray())
        {
            obs.OnNotify(value);
        }
    }
}
