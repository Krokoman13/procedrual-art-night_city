using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
enum Size
{
    width,
    height
}

public class Billboard : MonoBehaviour
{
    public Add currentAdvertisement_;

    [SerializeField] private MeshRenderer cube;
    [SerializeField] private MeshRenderer plane;

    float aspectRatio = 1.0f;

    [SerializeField] private float fixedSize = 1.0f;
    [SerializeField] private Size fixedOrientation = Size.width;
    [SerializeField] private float resolution = 1000f;

    [SerializeField, HideInInspector] private float yRotation = 0.0f;
    [SerializeField, HideInInspector] private float thickness = 0.1f;

    private void OnValidate()
    {
        SetAdvertisement(currentAdvertisement_);
    }

    public void SetAdvertisement(Add advertisement)
    {
        if (advertisement == null) return;
        currentAdvertisement_ = advertisement;
        aspectRatio = (float)currentAdvertisement_.width / (float)currentAdvertisement_.height;

        float width = 0;
        float height = 0;

        if (fixedOrientation == Size.width)
        {
            width = fixedSize;
            height = fixedSize / aspectRatio;
        } else
        {
            height = fixedSize;
            width = fixedSize * aspectRatio;
        }

        if (cube != null)
        {
            cube.transform.localScale = new Vector3(width, height, cube.transform.localScale.z);

            if (cube.sharedMaterial == null || cube.sharedMaterial.name != currentAdvertisement_.name)
            {
                cube.sharedMaterial = new Material(Shader.Find("HDRP/NeonShader"));
                cube.sharedMaterial.name = currentAdvertisement_.name;
            }
            cube.sharedMaterial.SetColor("_BaseColor", currentAdvertisement_.borderColor);
        }

        if (plane != null)
        {
            plane.transform.localScale = new Vector3(width, 1.0f, height) / 10.0f;
            if (plane.sharedMaterial == null ||  plane.sharedMaterial.name != currentAdvertisement_.name)
            {
                plane.sharedMaterial = new Material(Shader.Find("HDRP/UnlitBillBoardShader"));
                plane.sharedMaterial.name = currentAdvertisement_.name;
            }
            plane.sharedMaterial.SetTexture("_BaseMap", currentAdvertisement_.addSprite);
            plane.sharedMaterial.SetFloat("_PixelCountX", width * resolution);
            plane.sharedMaterial.SetFloat("_PixelCountY", height * resolution);
        }
    }

    public void SetSize(Vector3 size)
    {
        SetZ(size.z);

        float height = Math.Min(size.x / aspectRatio, size.y);

        SetY(height);
   
        if (cube != null)
        {
            cube.transform.localPosition = Quaternion.AngleAxis(yRotation, Vector3.up) * new Vector3(size.x /2.0f, size.y / 2.0f, thickness / 2.0f);
        }

        if (plane != null)
        {
            plane.transform.localPosition = Quaternion.AngleAxis(yRotation, Vector3.up) * new Vector3(size.x / 2.0f, size.y / 2.0f, -0.01f);
        }
    }

    public void SetZ(float z)
    {
        if (Math.Abs(thickness - z) < 0.0001) return;

        if (cube != null)
        { 
            cube.transform.localScale = new Vector3(cube.transform.localScale.x, cube.transform.localScale.y, z);
            cube.transform.localPosition = new Vector3(cube.transform.localPosition.x, cube.transform.localPosition.y, (z / 2.0f));
        }

        if (plane != null)
        {
            plane.transform.localPosition = new Vector3(plane.transform.localPosition.x, plane.transform.localPosition.y, -0.01f);
        }

        thickness = z;
    }

    public void SetX(float x)
    {
        float width = 0;
        float height = 0;

        if (fixedOrientation == Size.width)
        {
            fixedSize = x;
            width = fixedSize;
            height = fixedSize / aspectRatio;
        } else
        {
            height = fixedSize = x / aspectRatio;
            width = fixedSize * aspectRatio;
        }

        if (cube != null)
        {
            cube.transform.localScale = new Vector3(width, height, thickness);
            cube.transform.localPosition = Quaternion.AngleAxis(yRotation, Vector3.up) * new Vector3(x / 2.0f, height / 2.0f, thickness /2.0f);
        }

        if (plane != null)
        {
            plane.transform.localScale = new Vector3(width, 1.0f, height) / 10.0f;
            plane.transform.localPosition = Quaternion.AngleAxis(yRotation, Vector3.up) * new Vector3(x / 2.0f, height / 2.0f, -0.01f);
        }
    }

    public void SetY(float y)
    {
        float height = 0;
        float width = 0;

        if (fixedOrientation == Size.height)
        {
            fixedSize = y;
            height = fixedSize;
            width = fixedSize * aspectRatio;
        } else
        {
            width = fixedSize = y * aspectRatio;
            height = fixedSize / aspectRatio;
        }

        if (cube != null)
        {
            cube.transform.localScale = new Vector3(width, height, thickness);
            cube.transform.localPosition = Quaternion.AngleAxis(yRotation, Vector3.up) * new Vector3(width / 2.0f, y / 2.0f, thickness /2.0f);
        }

        if (plane != null)
        {
            plane.transform.localScale = new Vector3(width, 1.0f, height) / 10.0f;
            plane.transform.localPosition = Quaternion.AngleAxis(yRotation, Vector3.up) * new Vector3(width / 2.0f, y / 2.0f, -0.01f);

        }
    }

    public void setYRotation(float rotation)
    {
        if (Math.Abs(rotation - yRotation) < 0.0001) return;

        Quaternion rot = Quaternion.AngleAxis(rotation - yRotation, Vector3.up);

        if (cube != null)
        {
            cube.transform.localPosition = rot * cube.transform.localPosition;
            cube.transform.rotation = rot * cube.transform.rotation;
        }

        if (plane != null)
        {
            plane.transform.localPosition = rot * plane.transform.localPosition;
            plane.transform.rotation = rot * plane.transform.rotation;
        }

        yRotation = rotation;
    }
}
