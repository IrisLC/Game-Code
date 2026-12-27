using UnityEngine;

/// <summary>
/// Methods that can be used to aid various coding
/// 
/// To call these methods you can use Type.MethodName
/// ex. Vector3.With(); or if a vector3 is named vec vec.With();
/// </summary>
public static class ExtensionMethods
{
    /* Vector3 */
    /// <summary>
    /// Allows easy changing of specific parameters in a vector.
    /// 
    /// To use, you must specify the parameters you want to change, 
    /// anything not specified remains as the default of the existing vector.
    /// 
    /// ex. to change the y value to 5 of a vector3 named vec, call vec.With(y:5);
    /// </summary>
    /// <returns>The changed vector</returns>
    public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        return new Vector3(x ?? vector.x, y ?? vector.y, z ?? vector.z);
    }

    /// <summary>
    /// Adds specific floats to specific vector parameters
    /// 
    /// ex. to add 5 to the y value and 3 to the z value of a vector3 named vec, call vec.Add(y:5, z:3);
    /// </summary>
    /// <returns>The changed vector</returns>
    public static Vector3 Add(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        return new Vector3(vector.x + (x ?? 0), vector.y + (y ?? 0), vector.z + (z ?? 0));
    }

    /// <summary>
    /// adjusts a vector3 in relation to the rotation of a gameObject
    /// </summary>
    /// <param name="gameObjectTransform">The transform of the gameObject this calculation is being odne on</param>
    /// <returns>The Vector that represents the inputted vector3 in relation to the provided gameObject's rotation</returns>
    public static Vector3 AsForward(this Vector3 vector, Transform gameObjectTransform)
    {
        return gameObjectTransform.right * vector.x + gameObjectTransform.up * vector.y + gameObjectTransform.forward * vector.z;
    }

    /// <summary>
    /// adjusts a vector2 in relation to the rotation of a gameObject and outputs it as a vector3
    /// </summary>
    /// <param name="gameObjectTransform">The transform of the gameObject this calculation is being odne on</param>
    /// <returns>The Vector3 that represents the inputted vector2 in relation to the provided gameObject's rotation</returns>
    public static Vector3 AsForwardV3(this Vector2 vector, Transform gameObjectTransform)
    {
        return gameObjectTransform.right * vector.x + gameObjectTransform.forward * vector.y;
    }

    /// <summary>
    /// Allows easy changing of specific parameters in a vector.
    /// 
    /// To use, you must specify the parameters you want to change, 
    /// anything not specified remains as the default of the existing vector.
    /// 
    /// ex. to change the y value to 5 of a vector3 named vec, call vec.With(y:5);
    /// </summary>
    /// <returns>The changed vector</returns>
    public static Vector2 With(this Vector2 vector, float? x = null, float? y = null)
    {
        return new Vector2(x ?? vector.x, y ?? vector.y);
    }

    public static Vector2 AsVector2(this Vector3 vector)
    {
        return new Vector2(vector.x, vector.y);
    }

    /*Game Objects*/

    /// <summary>
    /// Use in place of GetComponent<T>()
    /// 
    /// Tries to get a component and if there is none it will add the component to the gameObject.
    /// 
    /// Ensures that GetComponent will never return null.
    /// </summary>
    /// <typeparam name="T">The kind of GameObject component you are trying to get</typeparam>
    /// <returns>The component on the gameObject</returns>
    public static T GetOrAdd<T>(this GameObject gameObject) where T : Component
    {
        T component = gameObject.GetComponent<T>();
        if (!component)
        {
            component = gameObject.AddComponent<T>();
        }

        return component;
    }

    /* Floats */
    /// <summary>
    /// scales the value from one range to another
    /// </summary>
    /// <param name="value">the value to be scaled</param>
    /// <param name="from1">the start of the initial range</param>
    /// <param name="to1">the end of the initial range</param>
    /// <param name="from2">the start of the new range</param>
    /// <param name="to2">the end of the new range</param>
    /// <returns>the scaled value</returns>
    public static float Remap(this float value, float from1, float to1, float from2, float to2)
    {
        return Mathf.Lerp(from2, to2, Mathf.InverseLerp(from1, to1, value));
    }

    /*Rect Transform*/
    public static void SetPivot(this RectTransform rect, Vector2 newPivot)
    {
        Vector2 oldOffsetMin = rect.offsetMin;
        Vector2 oldOffsetMax = rect.offsetMax;

        rect.pivot = newPivot;

        rect.offsetMin = oldOffsetMin;
        rect.offsetMax = oldOffsetMax;
    }
}
