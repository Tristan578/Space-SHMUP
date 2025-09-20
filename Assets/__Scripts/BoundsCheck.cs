using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine.Rendering;

/// <summary>
///Keeps a GameObject on screen.
///Note that this ONLY works for an orthographic Main Camera.
/// </summary>

public class BoundsCheck : MonoBehaviour
{
    [System.Flags]
    public enum  eScreenLocs { 
    onScreen = 0, // 0000 in binary (zero)
    offRight = 1, // 0001 in binary (one)
    offLeft = 2, // 0010 in binary (two)
    offUp = 4, // 0100 in binary (four)
    offDown = 8 // 1000 in binary (eight)
    }
    public enum eType { center, inset, outset };

    [Header("Inscribed")]
    public eType boundsType = eType.center;
    public float radius = 1f;
    public bool keepOnScreen = true;

    [Header("Dynamic")]
    public eScreenLocs screenLocs = eScreenLocs.onScreen;
    public float camWidth;
    public float camHeight;

    private void Awake()
    {
        camHeight = Camera.main.orthographicSize;
        camWidth = camHeight * Camera.main.aspect;
    }

    private void LateUpdate()
    {
        // Find the checkRadius that will enable center, inset, outset
        float checkRadius = 0;
        if (boundsType == eType.inset) checkRadius = -radius;
        if (boundsType == eType.outset) checkRadius = radius;

        Vector3 pos = transform.position;
        screenLocs = eScreenLocs.onScreen;

        // Restrict the X position to camWidth
        if (pos.x > camWidth + checkRadius)
            {
            pos.x = camWidth + checkRadius;
            screenLocs |= eScreenLocs.offRight; // Bitwise OR
        }
        if (pos.x < -camWidth - checkRadius)
        {
            pos.x = -camWidth - checkRadius;
            screenLocs |= eScreenLocs.offLeft; // Bitwise OR
        }

        // Restrict the Y position to camHeight
        if (pos.y > camHeight + checkRadius)
        {
            pos.y = camHeight + checkRadius;
            screenLocs |= eScreenLocs.offUp; // Bitwise OR
        }
        if (pos.y < -camHeight - checkRadius)
        {
            pos.y = -camHeight - checkRadius;
            screenLocs |= eScreenLocs.offDown; // Bitwise OR
        }
        if (keepOnScreen && !isOnScreen)
        // If keepOnScreen is true and the object has gone off screen
        {
            transform.position = pos;
            screenLocs = eScreenLocs.onScreen; // Reset screenLocs

        }
    }

    public bool isOnScreen
    {
        get { return (screenLocs == eScreenLocs.onScreen); }
    }

    public bool LocIs(eScreenLocs checkLoc)
    {
        if (checkLoc == eScreenLocs.onScreen) return isOnScreen;
        return ((screenLocs & checkLoc) == checkLoc);
    }
}
