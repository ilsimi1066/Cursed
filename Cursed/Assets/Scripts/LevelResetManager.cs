
using UnityEngine;

public class LevelResetManager : MonoBehaviour
{
    private LevelResettable[] resettableObjects;

    void Start()
    {
        resettableObjects = FindObjectsByType<LevelResettable>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (LevelResettable obj in resettableObjects)
        {
            obj.SaveInitialState();
        }

        Debug.Log("Stati iniziali del livello salvati!");
    }

    public void ResetLevel()
    {
        foreach (LevelResettable obj in resettableObjects)
        {
            if (obj != null)
                obj.ResetState();
        }

        Debug.Log("Livello ripristinato!");
    }
}

