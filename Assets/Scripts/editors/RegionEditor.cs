using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Region))]
public class EditorRegion : Editor
{
    void OnEnable()
    {

    }

    public override void OnInspectorGUI()
    {
        Region region = (Region)target;
        
        EditorGUI.BeginChangeCheck();

        // Minimum Size Section
        EditorGUILayout.Space();

        Vector3 newMinimum = EditorGUILayout.Vector3Field("Minimum Size", region.getMinimumNRotated());
        Vector3 newSize = EditorGUILayout.Vector3Field("Size", region.getSizeNRotated());

        if (EditorGUI.EndChangeCheck())
        {
            region.setMinimumNRotated(newMinimum);
            region.setSizeNRotated(newSize);

            EditorUtility.SetDirty(region);
        }

        EditorGUI.BeginChangeCheck();
        NullableVector3 newMax = region.getMaximumNRotated();
        bool hasMaxX = newMax.x.HasValue;
        bool hasMaxXnew = EditorGUILayout.Toggle("Has Maximum X", hasMaxX);

        if (!hasMaxXnew && hasMaxX)
        {
            newMax.x = null; // Clear maxX if toggled off
            hasMaxX = false;
        } else if (hasMaxX)
        {
            newMax.x = EditorGUILayout.FloatField("Maximum X", newMax.x.Value);
        } else if (hasMaxXnew)
        {
            newMax.x = region.size.x; // Set to current size if toggled on
            hasMaxX = true;
        }

        bool hasMaxY = newMax.y.HasValue;
        bool hasMaxYnew = EditorGUILayout.Toggle("Has Maximum Y", hasMaxY);
        if (!hasMaxYnew && hasMaxY)
        {
            newMax.y = null; // Clear maxY if toggled off
            hasMaxY = false;
        } else
        if (hasMaxY)
        {
            newMax.y = EditorGUILayout.FloatField("Maximum Y", newMax.y.Value);
        } else if (hasMaxYnew)
        {
            newMax.y = region.size.y; // Set to current size if toggled on
            hasMaxY = true;
        }

        bool hasMaxZ = newMax.z.HasValue;
        bool hasMaxZnew = EditorGUILayout.Toggle("Has Maximum Z", hasMaxZ);
        if (!hasMaxZnew && hasMaxZ)
        {
            newMax.z = null; // Clear maxZ if toggled off
            hasMaxZ = false;
        } else
        if (hasMaxZ)
        {
            newMax.z = EditorGUILayout.FloatField("Maximum Z", newMax.z.Value);
        } else if (hasMaxZnew)
        {
            newMax.z = region.size.z; // Set to current size if toggled on
            hasMaxZ = true;
        }

        if (EditorGUI.EndChangeCheck())
        {
            region.setMaximumNRotated(newMax);
            EditorUtility.SetDirty(region);
        }

        EditorGUI.BeginChangeCheck();
        YRotation newYRot = (YRotation)EditorGUILayout.EnumPopup("Y Rotation", region.yRotation);
        if (EditorGUI.EndChangeCheck())
        {
            region.yRotation = newYRot;
            EditorUtility.SetDirty(region);
        }

        base.OnInspectorGUI();
    }

    void OnSceneGUI()
    {
        Region region = (Region)target;
        
        Vector3 handleWorldPos = region.transform.TransformPoint(region.size);
        
        EditorGUI.BeginChangeCheck();
        Vector3 newHandlePos = Handles.PositionHandle(handleWorldPos, region.transform.rotation);
        
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(region, "Resize Region");
            
            // Convert back to local space and calculate new size
            Vector3 newLocalPos = region.transform.InverseTransformPoint(newHandlePos);
            region.size = newLocalPos;
            
            EditorUtility.SetDirty(region);
        }
    }
}