using UnityEngine;

[System.Serializable]
public enum BuildDirection
{
    X = 0,  // Build along X-axis (left to right)
    Y = 1,  // Build along Y-axis (bottom to top) 
    Z = 2   // Build along Z-axis (front to back)
}

public static class BuildDirectionExtensions
{
    /// <summary>
    /// Gets the Vector3 axis unit vector for the build direction
    /// </summary>
    public static Vector3 GetAxis(this BuildDirection direction)
    {
        return direction switch
        {
            BuildDirection.X => Vector3.right,
            BuildDirection.Y => Vector3.up,
            BuildDirection.Z => Vector3.forward,
            _ => Vector3.up
        };
    }
    
    /// <summary>
    /// Gets the component of a Vector3 along the build direction
    /// </summary>
    public static float GetComponent(this BuildDirection direction, Vector3 vector)
    {
        return direction switch
        {
            BuildDirection.X => vector.x,
            BuildDirection.Y => vector.y,
            BuildDirection.Z => vector.z,
            _ => vector.y
        };
    }
    
    /// <summary>
    /// Sets the component of a Vector3 along the build direction
    /// </summary>
    public static Vector3 SetComponent(this BuildDirection direction, Vector3 vector, float value)
    {
        return direction switch
        {
            BuildDirection.X => new Vector3(value, vector.y, vector.z),
            BuildDirection.Y => new Vector3(vector.x, value, vector.z),
            BuildDirection.Z => new Vector3(vector.x, vector.y, value),
            _ => vector
        };
    }
    
    /// <summary>
    /// Gets the perpendicular axes for centering positioning
    /// </summary>
    public static (int axis1, int axis2) GetPerpendicularAxes(this BuildDirection direction)
    {
        return direction switch
        {
            BuildDirection.X => (1, 2), // Y and Z
            BuildDirection.Y => (0, 2), // X and Z  
            BuildDirection.Z => (0, 1), // X and Y
            _ => (0, 2)
        };
    }
}

