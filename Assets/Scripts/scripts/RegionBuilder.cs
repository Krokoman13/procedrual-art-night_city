using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
class ActiveModule
{
    public ActiveModule(Region item1, List<Region> item2)
    {
        this.prefab = item1;
        this.instances = item2;
    }

    //prefab
    public Region prefab;
    //instances
    public List<Region> instances;
}

class FakeRegion
{
    public FakeRegion(Vector3 size, Vector3 minimum, NullableVector3 maximum, YRotation yRotation)
    {
        this.size_ = size;
        this.minimum_ = minimum;
        this.maximum_ = maximum;

        this.yRotation_ = yRotation;
    }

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
    }


    public Vector3 size
    {
        get { return Region.rotateVector(size_, yRotation_); }
        set
        {
            setSizeNRotated(Region.unRotateVector(value, yRotation_));
        }
    }

    public Vector3 minimum
    {
        get { return Region.rotateVector(minimum_, yRotation_); }
        set
        {
            setMinimumNRotated(Region.unRotateVector(value, yRotation_));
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
            return Region.rotateVector(maximum_, yRotation_);
        }
        set
        {
            setMaximumNRotated(Region.unRotateVector(value, yRotation_));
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


    private Vector3 size_;
    private Vector3 minimum_;
    private NullableVector3 maximum_;
    private YRotation yRotation_;
}

public class RegionBuilder : Region
{
    [Header("Build Configuration")]
    [SerializeField, HideInInspector] public BuildDirection buildDirection = BuildDirection.Y;
    [SerializeField] public List<Module> modules = new List<Module>();
    
    [SerializeField, HideInInspector] private List<ActiveModule> currentActive_ = new List<ActiveModule>();

    public void calculateMinimum()
    {
        Vector3 minSize = Vector3.zero;
        
        NullableVector3 newMax = new NullableVector3(0, 0, 0);

        foreach (Module module in modules)
        {
            // Add minimum size along build direction
            float buildAxisSize = buildDirection.GetComponent(module.region.minimum) * module.minAmount;
            minSize = buildDirection.SetComponent(minSize, buildDirection.GetComponent(minSize) + buildAxisSize);
            
            // Take maximum of other dimensions
            minSize = Vector3.Max(module.region.minimum, minSize);

            NullableVector3 moduleMax = module.region.maximum;
            // Handle max constraints for each axis
            newMax.x = UpdateAxisMax(newMax.x, moduleMax.x, module, BuildDirection.X);
            newMax.y = UpdateAxisMax(newMax.y, moduleMax.y, module, BuildDirection.Y);
            newMax.z = UpdateAxisMax(newMax.z, moduleMax.z, module, BuildDirection.Z);
        }

        NullableVector3 currentMaximum = getMaximumNRotated();

        if (currentMaximum.x != null && newMax.x == null)
        {
            newMax.x = currentMaximum.x;
        } else if (currentMaximum.x != null && newMax.x != null)
        { 
            newMax.x = Math.Abs(newMax.x.Value) > Math.Abs(currentMaximum.x.Value) ? newMax.x.Value : currentMaximum.x.Value;
        }

        if (currentMaximum.y != null && newMax.y == null)
        {
            newMax.y = currentMaximum.y;
        } else if (currentMaximum.y != null && newMax.y != null)
        { 
            newMax.y = Math.Abs(newMax.y.Value) > Math.Abs(currentMaximum.y.Value) ? newMax.y.Value : currentMaximum.y.Value;
        }

        if (currentMaximum.z != null && newMax.z == null)
        {
            newMax.z = currentMaximum.z;
        } else if (currentMaximum.z != null && newMax.z != null)
        { 
            newMax.z = Math.Abs(newMax.z.Value) > Math.Abs(currentMaximum.z.Value) ? newMax.z.Value : currentMaximum.z.Value;
        }

        setMaximumNRotated(newMax);
        setMinimumNRotated(Vector3.Max(getMinimumNRotated(), minSize));
    }

    private float? UpdateAxisMax(float? newMax, float? moduleMax, Module module, BuildDirection axis)
    {
        if (!moduleMax.HasValue)
        {
            return null;
        }

        if (newMax == null)
        {
            return null;
        }

        if (axis == buildDirection)
        {
            // For build direction, sum up the max sizes if not infinite
            if (!module.isInfinite)
            {
                return newMax + moduleMax.Value * module.maxAmount;
            }

            return null; // Infinite growth

        }

        // For other directions, take the maximum
        return Math.Abs(moduleMax.Value) > Math.Abs(newMax.Value) ? moduleMax.Value : newMax.Value;
    }

    protected override void onSizeChange()
    {
        base.onSizeChange();
        UpdateRegions();
    }

    public override void Rebuild()
    {
        List<Transform> toDestroy = new List<Transform>();
        foreach (Transform t in transform)
        {
            toDestroy.Add(t);
        }

        foreach (Transform child in toDestroy)
        {
            if (Application.isEditor && !Application.isPlaying)
            {
                DestroyImmediate(child.gameObject);
            } else
            {
                Destroy(child.gameObject);
            }
        }

        toDestroy.Clear();
        currentActive_.Clear();

        calculateMinimum();

        base.Rebuild();
    }

    public void UpdateRegions()
    {
        List<(Region, int)> toBuild = determineModulesToBuild();

        if (currentActive_.Count() != modules.Count)
        {
            currentActive_.Clear();

            for (int i = 0; i < modules.Count; i++)
            {
                currentActive_.Add(new ActiveModule(modules[i].region, new List<Region>()));
            }
        }

        // Clean up null references
        for (int i = 0; i < currentActive_.Count(); i++)
        {
            currentActive_[i].instances.RemoveAll(region => region == null || region.gameObject == null);
        }

        List<Transform> toDestroy = new List<Transform>();
        foreach (Transform child in transform)
        { 
            bool found = false;
            for (int i = 0; i < currentActive_.Count(); i++)
            {
                for (int j = 0; j < currentActive_[i].instances.Count(); j++)
                {
                    if (child == currentActive_[i].instances[j].transform)
                    {
                        found = true;
                        break;
                    }
                }
            }

            if (found) continue;

            toDestroy.Add(child);
        }

        foreach (Transform child in toDestroy)
        {
            if (Application.isEditor && !Application.isPlaying)
            {
                DestroyImmediate(child.gameObject);
            }
            else
            {
                Destroy(child.gameObject);
            }
        }

        // Manage region instances (create/destroy as needed)
        for (int i = 0; i < toBuild.Count(); i++)
        {
            // Remove excess regions
            while (toBuild[i].Item2 < currentActive_[i].instances.Count())
            {
                Region region = currentActive_[i].instances[currentActive_[i].instances.Count() - 1];
                currentActive_[i].instances.Remove(region);

                if (Application.isEditor && !Application.isPlaying)
                {
                    DestroyImmediate(region.gameObject);
                }
                else
                {
                    Destroy(region.gameObject);
                }
            }

            // Add missing regions
            while (toBuild[i].Item2 > currentActive_[i].instances.Count())
            {
                Region region = Instantiate<Region>(toBuild[i].Item1, transform);
                region.Rebuild();
                region.gameObject.name = toBuild[i].Item1.name;
               //region.setRotation((Int32)toBuild[i].Item1.yRotation + (Int32)yRotation); // Ensure correct rotation is set
                currentActive_[i].instances.Add(region);
            }
        }

        // Size and position all regions
        SizeAndPositionRegions();
    }

    private void SizeAndPositionRegions()
    {
        // First pass: Set all regions to minimum size along build direction
        float stackLength = 0;
        List<FakeRegion> toIncrease = new List<FakeRegion>();
        List<FakeRegion> fakeRegions = new List<FakeRegion>();

        foreach (ActiveModule activeModule in currentActive_)
        {
            foreach (Region region in activeModule.instances)
            {
                //reset rotation to original size
                FakeRegion fakeRegion = new FakeRegion(region.getSizeNRotated(), region.getMinimumNRotated(), region.getMaximumNRotated(), region.yRotation);
                fakeRegion.setRotation((Int32)activeModule.prefab.yRotation);
                fakeRegions.Add(fakeRegion);
            }
        }

        foreach (FakeRegion region in fakeRegions)
        {
            Vector3 regionSize = getSizeNRotated();
            float minBuildSize = buildDirection.GetComponent(region.minimum);
            regionSize = buildDirection.SetComponent(regionSize, minBuildSize);
            region.size = regionSize;

            toIncrease.Add(region);
            stackLength += Math.Abs(minBuildSize);
        }

        // Second pass: Distribute remaining space
        float availableSpace = buildDirection.GetComponent(getSizeNRotated());
        while (toIncrease.Count() != 0 && stackLength < availableSpace)
        {
            float toIncreaseWith = (availableSpace - stackLength) / toIncrease.Count();

            List<FakeRegion> canStillIncrease = new List<FakeRegion>();
            foreach (FakeRegion region in toIncrease)
            {
                float increasedWith = IncreaseRegionAlongBuildDirection(region, toIncreaseWith);
                if (increasedWith <= 0) continue;
                stackLength += increasedWith;
                canStillIncrease.Add(region);
            }

            toIncrease = canStillIncrease;
        }

        int i = 0;
        while (i < fakeRegions.Count())
        {
            foreach (ActiveModule activeModule in currentActive_)
            {
                foreach (Region region in activeModule.instances)
                {
                    region.setSizeNRotated(fakeRegions[i].getSizeNRotated());
                    i++;
                }
            }
        }

        // Third pass: Position all regions
        PositionRegionsAlongBuildDirection();
    }

    private float IncreaseRegionAlongBuildDirection(FakeRegion region, float amount)
    {
        Vector3 currentSize = region.size;
        float currentBuildSize = buildDirection.GetComponent(currentSize);
        float newBuildSize = currentBuildSize + amount;
        
        Vector3 newSize = buildDirection.SetComponent(currentSize, newBuildSize);
        region.size = newSize;
        
        // Return actual increase (might be constrained by max limits)
        return buildDirection.GetComponent(region.size) - currentBuildSize;
    }

    private void PositionRegionsAlongBuildDirection()
    {
        float stackOffset = 0;

        foreach (ActiveModule activeModule in currentActive_)
        {
            foreach (Region region in activeModule.instances)
            {
                Vector3 position = CalculateRegionPosition(region, stackOffset);
                region.transform.localPosition = rotateVector(position, yRotation);

                stackOffset += Math.Abs(buildDirection.GetComponent(region.size));

                region.setRotation((Int32)activeModule.prefab.yRotation+(Int32)yRotation);
            }
        }
    }

    private Vector3 CalculateRegionPosition(Region region, float stackOffset)
    {
        Vector3 currentSize = getSizeNRotated();
        Vector3 regionSize = region.size;

        Vector3 position = new Vector3(
            currentSize.x - Math.Abs(regionSize.x),
            currentSize.y - Math.Abs(regionSize.y),
            currentSize.z - Math.Abs(regionSize.z)) / 2.0f;

        float extraOffset = buildDirection.GetComponent(regionSize);

        if (extraOffset < 0)
        {
            extraOffset = Math.Abs(extraOffset);
        } else
        { 
            extraOffset = 0;
        }

        // Set position along build direction
        position = buildDirection.SetComponent(position, stackOffset + extraOffset);
        
        return position;
    }

    public List<(Region, int)> determineModulesToBuild()
    {
        List<(Region, int)> output = new List<(Region, int)>();
        float stackLength = 0;

        // Start with minimum amounts
        foreach (Module module in modules)
        { 
            output.Add((module.region, module.minAmount));
            stackLength += buildDirection.GetComponent(module.region.size) * module.minAmount;
        }

        // Greedily add more modules while space allows
        float availableSpace = buildDirection.GetComponent(getSizeNRotated());
        while (stackLength < availableSpace)
        {
            bool added = false;
            for (int i = 0; i < modules.Count(); i++)
            {
                if (!modules[i].isInfinite && output[i].Item2 >= modules[i].maxAmount) continue;
                
                float moduleSize = buildDirection.GetComponent(modules[i].region.size);
                if (stackLength + moduleSize > availableSpace) continue;
                
                output[i] = (output[i].Item1, output[i].Item2 + 1);
                stackLength += moduleSize;
                added = true;
            }

            if (!added) break;
        }

        return output;
    }

    private void OnValidate()
    {
        //calculateMinimum();
    }

    override protected void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Draw build direction indicator
        Gizmos.color = UnityEngine.Color.yellow;
        Vector3 center = transform.position + size / 2;
        Vector3 directionVector = buildDirection.GetAxis() * (buildDirection.GetComponent(size) * 0.1f);
        Gizmos.DrawRay(center, directionVector);
    }
}

