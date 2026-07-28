using UnityEngine;

// A generic singleton base class that can be inherited by any MonoBehaviour to make it a singleton.
public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    // Static instance property that holds the singleton instance of the class
    public static T Instance { get; private set; }

    // Awake is called when the script instance is being loaded. It ensures that only one instance of the singleton exists.
    protected virtual void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this as T;
    }

    // OnApplicationQuit is called when the application is quitting. It clears the singleton instance reference and destroys the game object.
    protected virtual void OnApplicationQuit()
    {
        Instance = null;
        Destroy(gameObject);
    }
}

// A singleton base class that persists across scene loads, ensuring that the instance is not destroyed when a new scene is loaded.
public abstract class PersistentSingleton<T> : Singleton<T> where T : MonoBehaviour
{
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
}
