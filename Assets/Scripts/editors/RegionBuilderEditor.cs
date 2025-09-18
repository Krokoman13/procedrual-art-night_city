using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RegionBuilder))]
public class RegionBuilderEditor : Editor
{
    bool liveUpdate = false;
    Vector3 handleWorldPos;
    bool mouseDown = false;

    public override void OnInspectorGUI()
    {
        RegionBuilder regionBuilder = (RegionBuilder)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Editor controls", EditorStyles.boldLabel);
        //tooltip for live update
        GUIContent liveUpdateTooltip = new GUIContent("Live Update", "If enabled, changes to the region will be applied immediately in the scene view.");
        liveUpdate = EditorGUILayout.Toggle(liveUpdateTooltip, liveUpdate);

        EditorGUI.BeginChangeCheck();
        // Build Direction Section
        GUILayout.Space(5);
        EditorGUILayout.LabelField("Build Configuration", EditorStyles.boldLabel);
        
        GUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Build Direction", GUILayout.Width(123));
        regionBuilder.buildDirection = (BuildDirection)EditorGUILayout.EnumPopup(regionBuilder.buildDirection);
        GUILayout.EndHorizontal();

        GUILayout.Space(10);


        Vector3 newMinimum = EditorGUILayout.Vector3Field("Minimum Size", regionBuilder.getMinimumNRotated());

        // Size Section
        Vector3 newSize = EditorGUILayout.Vector3Field("Size", regionBuilder.getSizeNRotated());
        if (EditorGUI.EndChangeCheck())
        {
            regionBuilder.setMinimumNRotated(newMinimum);
            regionBuilder.setSizeNRotated(newSize);
            EditorUtility.SetDirty(regionBuilder);
        }

        EditorGUI.BeginChangeCheck();
        NullableVector3 newMax = regionBuilder.getMaximumNRotated();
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
            newMax.x = regionBuilder.size.x; // Set to current size if toggled on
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
            newMax.y = regionBuilder.size.y; // Set to current size if toggled on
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
            newMax.z = regionBuilder.size.z; // Set to current size if toggled on
            hasMaxZ = true;
        }

        if (EditorGUI.EndChangeCheck())
        {
            regionBuilder.setMaximumNRotated(newMax);
            EditorUtility.SetDirty(regionBuilder);
        }

        EditorGUI.BeginChangeCheck();
        YRotation newYRot = (YRotation)EditorGUILayout.EnumPopup("Y Rotation", regionBuilder.yRotation);
        if (EditorGUI.EndChangeCheck())
        {
            regionBuilder.yRotation = newYRot;
            EditorUtility.SetDirty(regionBuilder);
        }

        EditorGUI.BeginChangeCheck();

        // Display helpful info about the current configuration
        if (regionBuilder.modules != null && regionBuilder.modules.Count > 0)
        {
            GUILayout.Space(10);
            EditorGUILayout.LabelField("Build Info", EditorStyles.boldLabel);
            
            float buildAxisSize = regionBuilder.buildDirection.GetComponent(regionBuilder.size);
            EditorGUILayout.LabelField($"Available Space ({regionBuilder.buildDirection}): {buildAxisSize:F2}");
            
            // Calculate and display minimum required space
            float minRequired = 0;
            foreach (var module in regionBuilder.modules)
            {
                if (module.region != null)
                {
                    minRequired += regionBuilder.buildDirection.GetComponent(module.region.minimum) * module.minAmount;
                }
            }
            EditorGUILayout.LabelField($"Minimum Required: {minRequired:F2}");
            
            if (minRequired > buildAxisSize)
            {
                EditorGUILayout.HelpBox("Size is too small for minimum module requirements!", MessageType.Warning);
            }
            else
            {
                float excess = buildAxisSize - minRequired;
                EditorGUILayout.LabelField($"Excess Space: {excess:F2}");
            }
        }

        //Button
        if (GUILayout.Button("Rebuild Regions"))
        {
            regionBuilder.Rebuild();
        }

        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(regionBuilder);
        }

        base.OnInspectorGUI();
    }

    void OnSceneGUI()
    {
        RegionBuilder regionBuilder = (RegionBuilder)target;

        Event e = Event.current;
        bool changed = false;

        if (e.type == EventType.MouseUp && e.button == 0)
        {
            if (mouseDown) changed = true;
            mouseDown = false;
        }

        if (e.type == EventType.MouseDown && e.button == 0)
        {
            if (!mouseDown) changed = true;
            mouseDown = true;
        }

        EditorGUI.BeginChangeCheck();

        Vector3 newPos = Handles.PositionHandle(handleWorldPos, regionBuilder.transform.rotation);

        if (EditorGUI.EndChangeCheck())
        {
            changed = true;
            handleWorldPos = newPos;
        }

        if (e.type == EventType.MouseDrag && !changed)
        {
            handleWorldPos = regionBuilder.transform.TransformPoint(regionBuilder.size);
        }

        if (changed)
        {
            if (liveUpdate || !mouseDown)
            {
                Undo.RecordObject(regionBuilder, "Resize Region");

                Vector3 newLocalPos = regionBuilder.transform.InverseTransformPoint(handleWorldPos);
                regionBuilder.size = newLocalPos;

                EditorUtility.SetDirty(regionBuilder);
            }
        }

        if (!mouseDown)
        {
            handleWorldPos = regionBuilder.transform.TransformPoint(regionBuilder.size);
        }

        // Draw build direction indicator
        Handles.color = Color.yellow;
        Vector3 center = regionBuilder.transform.position + regionBuilder.size / 2;
        Vector3 buildDirection = regionBuilder.buildDirection.GetAxis();
        float buildAxisLength = regionBuilder.buildDirection.GetComponent(regionBuilder.size);
        Vector3 arrowEnd = center + buildDirection * (buildAxisLength * 0.3f);

        Handles.ArrowHandleCap(0, center, Quaternion.LookRotation(buildDirection), buildAxisLength * 0.3f, EventType.Repaint);

        // Add a label showing the build direction
        Handles.Label(arrowEnd + buildDirection * 1f, $"Build Direction: {regionBuilder.buildDirection}");
    }
}

