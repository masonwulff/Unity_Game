using System.Collections.Generic;
using UnityEngine;

public interface IObserver<T>
{ // to allow the IObserver to be told that the thing they are observing has changed
    public void Notify(T thing);
}

public abstract class IObservable<T>
{
    private List<IObserver<T>> _observers;

    // to create the list of observers
    public IObservable()
    {
        _observers = new();
    }

    // add a Iobserver to your list
    public void Register(IObserver<T> obs)
    {
        _observers.Add(obs);
    }

    public void NotifyAll()
    {
        // Notify all of the observers that are observering you
        foreach (var obs in _observers)
        {
            obs.Notify(GetObserved());
        }
    }

    // to return the IOservable object
    public abstract T GetObserved();
}
