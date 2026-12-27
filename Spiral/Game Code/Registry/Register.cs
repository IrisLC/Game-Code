using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Register : MonoBehaviour
{
    /// <summary>
    /// true iff this gameObject should be set to inactive once it has registered itself.
    /// </summary>
    [SerializeField] bool DisableOnRegister;
    /// <summary>
    /// The parent object, if any, to disable once this gameObject has been registered.
    /// </summary>
    [SerializeField] GameObject ExternalDisableOnRegister = null;
    /// <summary>
    /// The keys this gameObject will be registered under
    /// </summary>
    [SerializeField] List<RegisterInfo> Keys;
    void Awake()
    {
        // Register this gameObject to all provided keys.
        foreach (RegisterInfo info in Keys)
        {
            if (info.Key == "")
            {
                Debug.LogError($"No key specified for gameObject {gameObject.name}");
                continue;
            }

            if (!info.IsList)
            {
                GORegistry.RegisterObject(info.Key, gameObject, info.ShouldNotOverwriteObject);
            }
            else
            {
                GORegistry.RegisterToList(info.Key, gameObject);
            }
        }

        if (DisableOnRegister || ExternalDisableOnRegister != null)
        {
            GameManager gameManager = ServiceLocator<GameManager>.GetService();
            if (gameManager != null)
            {
                // gameManager is the one object we can trust to never be inactive, so these coroutines are called on it
                // otherwise, when the root objects of the scene are set inactive, the coroutines will stop
                gameManager.StartCoroutine(DisableObjects());
            }
            else
            {
                // this should only ever be an issue for the other objects in AlwaysActive
                StartCoroutine(DisableObjects());
            }
        }
    }

    /// <summary>
    /// Disables any objects set to be disabled at the end of the frame.
    /// </summary>
    /// <returns></returns>
    IEnumerator DisableObjects()
    {
        yield return new WaitForEndOfFrame(); // Must wait till end of frame or else may cause other gameObjects to not register themselves.
        if (DisableOnRegister)
        {
            gameObject.SetActive(false);
        }
        if (ExternalDisableOnRegister != null)
        {
            ExternalDisableOnRegister.SetActive(false);
        }
    }

    void OnDestroy()
    {
        foreach (RegisterInfo info in Keys)
        {
            if (!info.IsList)
            {
                GORegistry.UnregisterObject(info.Key);
            }
            else
            {
                GORegistry.UnregisterObjectFromList(info.Key, gameObject);
            }
        }
    }



    [Serializable]
    struct RegisterInfo
    {

        /// <summary>
        /// The key to store the gameObject under in the registry.
        /// </summary>
        [SerializeField] GORegistry.KnownKeys knownKey;
        /// <summary>
        /// The key to store the gameObject under in the registry.
        /// </summary>
        [SerializeField] string customKey;
        /// <summary>
        /// Whether or not this gameObject should be added to a list of gameObjects with the same key.
        /// </summary>
        public bool IsList;
        /// <summary>
        /// If set to true, if there is already a gameObject existing at this key, 
        ///     then this gameObject will not be registered to the key. Has no effect if marked as IsList.
        /// </summary>
        public bool ShouldNotOverwriteObject;
        /// <summary>
        /// The key to register this gameObject under. 
        /// Will try to use the provided knownKey, but if there is no knownKey will use the provided custom key instead.
        /// </summary>
        public string Key
        {
            get
            {
                if (knownKey != GORegistry.KnownKeys.Null) return knownKey.ToString();
                else return customKey;
            }
        }
    }
}
