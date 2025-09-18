using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Module
{
    [SerializeField] private Region prefab_;
    [SerializeField] private int minAmount_ = 0;
    [SerializeField] private int maxAmount_ = 1;

    public Region region
    {
        get { return prefab_; }
        set { prefab_ = value; }
    }

    public int minAmount
    {
        get { return minAmount_; }
        set 
        { 
            minAmount_ = Mathf.Max(0, value); // Cannot be less than 0
            if (maxAmount_ > 0 && minAmount_ > maxAmount_)
            {
                maxAmount_ = minAmount_; // Ensure max is not less than min
            }
        }
    }

    public int maxAmount
    {
        get { return maxAmount_; }
        set 
        { 
            maxAmount_ = value;
            if (maxAmount_ > 0 && maxAmount_ < minAmount_)
            {
                minAmount_ = maxAmount_; // Ensure min is not greater than max
            }
        }
    }

    public bool isInfinite => maxAmount_ < 1;
    public int effectiveMaxAmount => isInfinite ? int.MaxValue : maxAmount_;
}
