using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "Add", menuName = "ScriptableObjects/Add", order = 1)]
public class Add : ScriptableObject
{
    public Texture2D addSprite;
    [SerializeField] int2 size = new int2(512, 512);
    public Color borderColor = new Color(1,1,1,1);

    public float width
    {
        get { return (float)size.x; }
    }

    public float height
    {
        get { return (float)size.y; }
    }
}
