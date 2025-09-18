using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.Rendering.DebugUI;

[Serializable]
public enum YRotation
{ 
    deg0 = 0,
    deg90 = 90,
    deg180 = 180,
    deg270 = 270,
}

[Serializable]
public struct NullableVector3
{
    [SerializeField, HideInInspector] private float x_;
    [SerializeField, HideInInspector] private bool hasX_;

    [SerializeField, HideInInspector] private float y_;
    [SerializeField, HideInInspector] private bool hasY_;

    [SerializeField, HideInInspector] private float z_;
    [SerializeField, HideInInspector] private bool hasZ_;

    public float? x
    {
        get { return hasX_ ? x_ : null; }
        set
        {
            if (value.HasValue)
            {
                x_ = value.Value;
                hasX_ = true;
            }
            else
            {
                hasX_ = false;
            }
        }
    }


    public float? y
    {
        get { return hasY_ ? y_ : null; }
        set
        {
            if (value.HasValue)
            {
                y_ = value.Value;
                hasY_ = true;
            }
            else
            {
                hasY_ = false;
            }
        }
    }

    public float? z
    { 
        get { return hasZ_ ? z_ : null; }
        set
        {
            if (value.HasValue)
                {
                z_ = value.Value;
                hasZ_ = true;
            }
            else
            {
                hasZ_ = false;
            }
        }
    }

    public NullableVector3(float? x_a, float? y_a, float? z_a)
    {
        hasX_ = x_a.HasValue;
        if (hasX_) x_ = x_a.Value;
        else x_ = 0;

        hasY_ = y_a.HasValue;
        if (hasY_) y_ = y_a.Value;
        else y_ = 0;

        hasZ_ = z_a.HasValue;
        if (hasZ_) z_ = z_a.Value;
        else z_ = 0;
    }
    public Vector3 toVector3(Vector3 defaultValue)
    {
        return new Vector3(x ?? defaultValue.x, y ?? defaultValue.y, z ?? defaultValue.z);
    }

    static public Vector3 Min(Vector3 v1, NullableVector3 v2)
    {
        return new Vector3(v2.x.HasValue ? Mathf.Min(v1.x, v2.x.Value) : v1.x,
                           v2.y.HasValue ? Mathf.Min(v1.y, v2.y.Value) : v1.y,
                           v2.z.HasValue ? Mathf.Min(v1.z, v2.z.Value) : v1.z);
    }

    static public NullableVector3 Max(Vector3 v1, NullableVector3 v2)
    {
        return new NullableVector3(
            !v2.x.HasValue ? null : Mathf.Max(v1.x, v2.x.Value),
            !v2.y.HasValue ? null : Mathf.Max(v1.y, v2.y.Value),
            !v2.z.HasValue ? null : Mathf.Max(v1.z, v2.z.Value)
        );
    }
}

public class Region : MonoBehaviour
{
    [SerializeField, HideInInspector] protected Color color_;
    [SerializeField, HideInInspector] private Vector3 size_ = Vector3.one;
    [SerializeField, HideInInspector] private Vector3 minimum_ = Vector3.one * 0.1f;
    [SerializeField, HideInInspector] NullableVector3 maximum_ = new NullableVector3(null, null, null);
    [SerializeField, HideInInspector] private YRotation yRotation_;

    public UnityEvent<Vector3> onSizeChangedEvent = null;
    public UnityEvent<Vector3> onSizeUnrotatedChangedEvent = null;
    public UnityEvent<float> onRotationChangedEvent = null;
    public UnityEvent onRebuildEvent = null;

    public Vector3 getSizeNRotated() { return size_; }
    public void setSizeNRotated(Vector3 value)
    {
        value = Vector3.Max(minimum_, value);

        value = NullableVector3.Min(value, maximum_);

        if ((value - size_).sqrMagnitude < 0.0001f)
        {
            return; // no change
        }

        size_ = value;
        onSizeChange();
        onSizeChangedEvent?.Invoke(size);
        onSizeUnrotatedChangedEvent?.Invoke(size_);
    }

    static public Vector3 rotateVector(Vector3 value, YRotation yRotation)
    {
        switch (yRotation)
        {
            case YRotation.deg0:
                return value;
            case YRotation.deg90:
                return new Vector3(value.z, value.y, -value.x);

            case YRotation.deg180:
                return new Vector3(-value.x, value.y, -value.z);

            case YRotation.deg270:
                return new Vector3(-value.z, value.y, value.x);

        }

        return new Vector3(0, 0, 0);
    }

    static public NullableVector3 rotateVector(NullableVector3 value, YRotation yRotation)
    {
        switch (yRotation)
        {
            case YRotation.deg0:
                return value;
            case YRotation.deg90:
                return new NullableVector3(
                    value.z,
                    value.y,
                    value.x != null ? -value.x.Value : null);

            case YRotation.deg180:
                return new NullableVector3(
                    value.x != null ? -value.x.Value : null,
                    value.y,
                    value.z != null ? -value.z.Value : null);

            case YRotation.deg270:
                return new NullableVector3(
                    value.z != null ? -value.z.Value : null,
                    value.y,
                    value.x);

        }

        return new NullableVector3(null, null, null);
    }

    static public Vector3 unRotateVector(Vector3 value, YRotation yRotation)
    {
        Vector3 result = value;

        switch (yRotation)
        {
            case YRotation.deg0:
                return value;
            case YRotation.deg90:
                return new Vector3(-value.z, value.y, value.x);
            case YRotation.deg180:
                return new Vector3(-value.x, value.y, -value.z);
            case YRotation.deg270:
                return new Vector3(value.z, value.y, -value.x);
        }

        return result;
    }

    static public NullableVector3 unRotateVector(NullableVector3 value, YRotation yRotation)
    {
        NullableVector3 tempVector = value;

        //unrotate the vector
        switch (yRotation)
        {
            case YRotation.deg0:
                break;
            case YRotation.deg90:
                tempVector = new NullableVector3(
                    value.z != null ? -value.z : null,
                    value.y,
                    value.x);
                break;
            case YRotation.deg180:
                tempVector = new NullableVector3(
                    value.x != null ? -value.x : null,
                    value.y,
                    value.z != null ? -value.z : null);
                break;
            case YRotation.deg270:
                tempVector = new NullableVector3(
                    value.z,
                    value.y,
                    value.x != null ? -value.x : null);
                break;
        }

        return tempVector;
    }

    public Vector3 size
    {
        get { return rotateVector(size_, yRotation_); }
        set
        {
            setSizeNRotated(unRotateVector(value, yRotation_));
        }
    }

    public Vector3 minimum
    {
        get { return rotateVector(minimum_, yRotation_); }
        set
        {
            setMinimumNRotated(unRotateVector(value, yRotation_));
        }
    }

    public void setMinimumNRotated(Vector3 value)
    {
        value = Vector3.Max(Vector3.zero, value);

        if ((value - minimum_).sqrMagnitude < 0.0001f)
        {
            return; // no change
        }

        minimum_ = value;
        maximum_ = NullableVector3.Max(minimum_, maximum_);
        setSizeNRotated(size_);
    }

    public Vector3 getMinimumNRotated()
    {
        return minimum_;
    }

    public NullableVector3 maximum
    {
        get
        {
            return rotateVector(maximum_, yRotation_);
        }
        set
        {
            setMaximumNRotated(unRotateVector(value, yRotation_));
        }
    }

    public void setMaximumNRotated(NullableVector3 value)
    {
        maximum_ = value;
        minimum_ = NullableVector3.Min(minimum_, maximum_);
        setSizeNRotated(size_); // to enforce the maximum size
    }

    public NullableVector3 getMaximumNRotated()
    {
        return maximum_;
    }

    public YRotation yRotation
    {
        get { return yRotation_; }
        set
        {
            if (yRotation_ == value)
            {
                return; // no change
            }

            yRotation_ = value;

            onSizeChange();
            onSizeChangedEvent?.Invoke(size);
            onRotationChangedEvent?.Invoke((float)yRotation_);
        }
    }

    public void setRotation(Int32 yRotationInt)
    {
        yRotationInt = yRotationInt % 360;

        switch (yRotationInt)
        {
            case 0:
                yRotation = YRotation.deg0; 
                break;
            case 90: 
                yRotation = YRotation.deg90; 
                break;
            case 180:
                yRotation = YRotation.deg180;
                break;
            case 270:
                yRotation = YRotation.deg270;
                break;

            default:
                throw new ArgumentOutOfRangeException("rotatateAroundY must be 0, 90, 180 or 270");
        }
    }


    public Color color
    {
        get
        { 
            if (color_.a < 0.1f)
            {
                color_ = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value, 1f);
            }
            return color_;
        }
    }
   

    virtual protected void OnDrawGizmosSelected()
    {
        //draw cube in the editor
        Gizmos.color = color;
        // Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, size);
        Vector3 rotatedSize = size;
        Vector3 start = transform.position + rotatedSize / 2;
        Gizmos.DrawWireCube(start, rotatedSize);
    }

    virtual protected void onSizeChange()
    { 
    }

    virtual public void Rebuild()
    { 
        onSizeChange();

        onRotationChangedEvent?.Invoke((float)yRotation_);
        onSizeChangedEvent?.Invoke(size);
        onSizeUnrotatedChangedEvent?.Invoke(size_);
        onRebuildEvent?.Invoke();
    }

    public float increaseY(float value)
    {
        float startY = size.y;
        size = new Vector3 (size.x, size.y + value, size.z);

        float endY = size.y;
        return endY - startY;
    }
}
