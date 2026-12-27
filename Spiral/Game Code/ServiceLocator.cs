
using UnityEngine;

/// <summary>
/// Class used for singleton-type classes to provide references to themselves, 
///     and then for other classes to get those references.
/// </summary>
/// <typeparam name="T">The class being registered/requested</typeparam>
public static class ServiceLocator<T>
{
    private static T _Service;

    public static void ProvideService(T Service)
    {
        _Service = Service;
    }

    public static T GetService()
    {
#if UNITY_EDITOR // we don't need this check in build
        if (_Service is null)
        {
            Debug.LogWarning($"Trying to get service for {typeof(T).Name} but value is null.");
        }
#endif
        return _Service;
    }
}
