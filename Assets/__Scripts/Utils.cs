using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Utils : MonoBehaviour
{
    // ... (BezierNonAlloc method remains the same) ...
    static public Vector3 BezierNonAlloc(float u, Vector3[] points, Vector3[] buffer)
    {
        if (buffer.Length < points.Length)
        {
            Debug.LogError("Buffer is too small for Bezier calculation!");
            return Vector3.zero;
        }
        for (int i = 0; i < points.Length; i++)
        {
            buffer[i] = points[i];
        }
        int pointsToProcess = points.Length;
        for (int i = 1; i < pointsToProcess; i++)
        {
            for (int j = 0; j < pointsToProcess - i; j++)
            {
                buffer[j] = Vector3.LerpUnclamped(buffer[j], buffer[j + 1], u);
            }
        }
        return buffer[0];
    }

    //==Materials Functions ==============================================
    /// <summary>
    /// Returns a list of all Material INSTANCES on this GameObject and its children.
    /// </summary>
    /// <param name="go">The GameObject on which to search for Renderers</param>
    static public Material[] GetAllMaterials(GameObject go)
    {
        Renderer[] rends = go.GetComponentsInChildren<Renderer>();
        List<Material> mats = new List<Material>();
        foreach (Renderer r in rends)
        {
            // >>> FIX: Changed r.sharedMaterials to r.materials <<<
            // This forces Unity to create a unique instance of the material
            // for this specific GameObject.
            mats.AddRange(r.materials);
        }
        return (mats.ToArray());
    }
}

