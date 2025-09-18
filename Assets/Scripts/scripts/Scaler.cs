using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Region))]
public class Scaler : MonoBehaviour
{
    [SerializeField, HideInInspector] private Region region_;
    [SerializeField] public Transform target;
    [SerializeField, HideInInspector] private bool hasTarget_ = false;
    [SerializeField] public Vector3 scaleMultiplier = Vector3.one;
    [SerializeField] public Vector3 padding = Vector3.zero;
    [SerializeField] public Vector3 offset = Vector3.one * 0.5f;

    private Vector3 previousSize = Vector3.zero;

    virtual public void ScaleTarget(Vector3 size)
    {
        if (target == null) return;
        target.localScale = new Vector3(
            size.x * scaleMultiplier.x + (size.x / Math.Abs(size.x) * padding.x), 
            size.y * scaleMultiplier.y + (size.y / Math.Abs(size.y) * padding.y), 
            size.z * scaleMultiplier.z + (size.z / Math.Abs(size.z) * padding.z)
            );

        target.localPosition = new Vector3(
            offset.x * size.x,
            offset.y * size.y,
            offset.z * size.z
        );
    }

    private void Update()
    {
        if (region_ == null)
        {
            region_ = GetComponent<Region>();
            return;
        }

        if (Vector3.Distance(region_.size, previousSize) < 0.001f) return;
        ScaleTarget(region_.size);
        previousSize = region_.size;
    }

    private void OnValidate()
    {
        if (target != null) ScaleTarget(region_.size); ;

        if (hasTarget_ == (target != null)) return;

        if (target != null)
        {
            scaleMultiplier = target.localScale;
        } else
        {
            scaleMultiplier = Vector3.one;
        }

        hasTarget_ = target!=null;
    }
}
