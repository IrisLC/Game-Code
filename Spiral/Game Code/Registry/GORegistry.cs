using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public static class GORegistry
{
    // ADD NEW KEYS TO BACK OF ENUM OR EVERY REGISTER WITH A KEY AFTER IT WILL NEED TO BE RESET IN EDITOR!!!
    /// <summary>
    /// The keys we are expecting to be in the registry, used to allow autocomplete and not having to worry about typos
    /// </summary>
    public enum KnownKeys
    {
        Null,
        // Cameras
        OfficeCameras, SitCamera, StandCamera,
        // UI's
        PauseUI, ComputerUI,
        // Task Holders
        EmailHolder, IRHolder, PrintHolder, WeatherHolder, PTOHolder,
        // Task Button Holders
        IncomingEmailButtonHolder, OutgoingEmailButtonHolder, IRButtonHolder, WeatherButtonHolder, PTOButtonHolder,
        // Misc. Computer Elements
        DayText, WeatherImage, WeatherText, ToDoList, PaperRenderer, TaskWindow,
        // Office Walk Elements
        SitStandCollider, WalkBody,
        // Computer Animations
        CameraBlur, TaskDoneFlash,
        // Phone
        PhoneUI, PhoneHomeScreen, PhonePhotos, Contacts, ContactList, Texts, Mom, Friend, exitMessages, exitPhone, Choices,
        // Home Elements 
        BeginningOption, SleepButton, WorkMoreButton, DesktopSleep, WaitingPanel,
        // Spiral
        SpiralPlayer, Goal, Enemies,
        // Misc.
        HideInIntro, PauseScreen, SmallTime, LargeTime, PrintButton, PrintTab, MainTime, ShippingHolder, ShippingButtonHolder,
        EPAHolder, EPAButtonHolder
    }

    /// <summary>
    /// The gameObjects registered to a key
    /// </summary>
    static Dictionary<string, GameObject> singleObjects = new();
    /// <summary>
    /// The gameObjects registered to a key marked as IsList
    /// </summary>
    static Dictionary<string, List<GameObject>> gameObjectLists = new();

    /// <summary>
    /// Registers a gameObject to a provided key, will replace any gameObjects already assigned to this key.
    /// </summary>
    public static void RegisterObject(KnownKeys Key, GameObject gameObject, bool doNotReplaceExisting = false)
    {
        RegisterObject(Key.ToString(), gameObject, doNotReplaceExisting);
    }

    /// <summary>
    /// Registers a gameObject to a provided key, will replace any gameObjects already assigned to this key.
    /// </summary>
    /// <param name="doNotReplaceExisting">If true and a gameObject already exists at this key, will not replace the existing gameObjects.</param>
    public static void RegisterObject(string Key, GameObject gameObject, bool doNotReplaceExisting = false)
    {
        if (singleObjects.ContainsKey(Key) && singleObjects[Key])
        {
            if (doNotReplaceExisting)
            {
                return;
            }
            // if the key is replacing a new object, add that replaced object to the overwrittenObjects
            singleObjects[Key] = gameObject;
            Debug.LogWarning("A gameObject with key " + Key + " already exists, replacing existing object with this.");
            Debug.LogWarning("Game object name was: " + singleObjects[Key].name + ", and is now: " + gameObject.name);
        }
        else
        {
            singleObjects.Add(Key, gameObject);
        }
    }

    /// <summary>
    /// Registers a gameObject to a list associated with the provided key.
    /// </summary>
    public static void RegisterToList(KnownKeys Key, GameObject gameObject)
    {
        RegisterToList(Key.ToString(), gameObject);
    }
    /// <summary>
    /// Registers a gameObject to a list associated with the provided key.
    /// </summary>
    public static void RegisterToList(string Key, GameObject gameObject)
    {
        if (gameObjectLists.ContainsKey(Key))
        {
            gameObjectLists[Key].Add(gameObject);

        }
        else
        {
            List<GameObject> list = new()
            {
                gameObject
            };

            gameObjectLists.Add(Key, list);
        }
    }

    /// <summary>
    /// Gets the gameObject associated with the provided key.
    /// </summary>
    public static GameObject GetObject(KnownKeys Key)
    {
        return GetObject(Key.ToString());
    }

    /// <summary>
    /// Gets the gameObject associated with the provided key.
    /// </summary>
    public static GameObject GetObject(string Key)
    {
        Assert.IsTrue(singleObjects.ContainsKey(Key), $"Dictionary does not contain a gameObject with the key {Key}");
        Assert.IsNotNull(singleObjects[Key], $"Gameobject at key: {Key}  is null, likely has been deleted.");
        return singleObjects[Key];
    }

    /// <summary>
    /// Gets the list of gameObjects associated with the provided key.
    /// </summary>
    /// <returns>A List of GameObjects that have been registered to the key.</returns>
    public static List<GameObject> GetObjects(KnownKeys Key)
    {
        return GetObjects(Key.ToString());
    }

    /// <summary>
    /// Gets the list of gameObjects associated with the provided key.
    /// </summary>
    /// <returns>A List of GameObjects that have been registered to the key.</returns>
    public static List<GameObject> GetObjects(string Key)
    {
        Assert.IsTrue(gameObjectLists.ContainsKey(Key), $"Dictionary does not contain a list with the key {Key}");
        Assert.IsFalse(gameObjectLists[Key].Count == 0, $"List at key \"{Key}\"  is empty.");
        return gameObjectLists[Key];
    }

    /// <summary>
    /// Removes the GameObject and its key from the registry.
    /// </summary>
    public static void UnregisterObject(KnownKeys Key)
    {
        UnregisterObject(Key.ToString());
    }

    /// <summary>
    /// Removes the GameObject and its key from the registry.
    /// </summary>
    public static void UnregisterObject(string Key)
    {
        singleObjects.Remove(Key);
    }

    /// <summary>
    /// Removes the GameObject from the list associated with the key. 
    /// If the list would be set to empty, removes the key entry as well.
    /// </summary>
    public static void UnregisterObjectFromList(KnownKeys Key, GameObject gameObject)
    {
        UnregisterObjectFromList(Key.ToString(), gameObject);
    }
    /// <summary>
    /// Removes the GameObject from the list associated with the key. 
    /// If the list would be set to empty, removes the key entry as well.
    /// </summary>
    public static void UnregisterObjectFromList(string Key, GameObject gameObject)
    {
        if (gameObjectLists.TryGetValue(Key, out List<GameObject> list))
        {
            list.Remove(gameObject);
            if (list.Count == 0)
            {
                gameObjectLists.Remove(Key);
            }
        }


    }
}
