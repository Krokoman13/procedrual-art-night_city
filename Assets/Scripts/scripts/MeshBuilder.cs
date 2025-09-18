using System.Collections.Generic;
using UnityEngine;

public class MeshBuilder
{
    private List<Vector3> vertices = new List<Vector3>();
    private List<Vector2> uvs = new List<Vector2>();
    private List<List<int>> subMeshTriangles = new List<List<int>>();
    private int subMeshCount = 0;

    public MeshBuilder(int initialSubMeshCount = 2)
    {
        SetSubMeshCount(initialSubMeshCount);
    }

    public void SetSubMeshCount(int count)
    {
        subMeshCount = count;
        subMeshTriangles.Clear();
        for (int i = 0; i < subMeshCount; i++)
        {
            subMeshTriangles.Add(new List<int>());
        }
    }

    public int AddVertex(Vector3 pos, Vector2 uv)
    {
        vertices.Add(pos);
        uvs.Add(uv);
        return vertices.Count - 1;
    }

    public int AddVertex(Vector3 pos, Vector2 uv, Vector3 normal)
    {
        return AddVertex(pos, uv);
    }

    public void AddTriangle(int i0, int i1, int i2, int subMesh = 0)
    {
        if (subMesh >= 0 && subMesh < subMeshCount)
        {
            subMeshTriangles[subMesh].Add(i0);
            subMeshTriangles[subMesh].Add(i1);
            subMeshTriangles[subMesh].Add(i2);
        }
    }

    public void AddQuad(int i0, int i1, int i2, int i3, int subMesh = 0)
    {
        // First triangle: i0, i1, i2
        AddTriangle(i0, i1, i2, subMesh);
        // Second triangle: i0, i2, i3
        AddTriangle(i0, i2, i3, subMesh);
    }

    public void AddQuadWithUVs(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3, Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3, int subMesh = 0)
    {
        int i0 = AddVertex(v0, uv0);
        int i1 = AddVertex(v1, uv1);
        int i2 = AddVertex(v2, uv2);
        int i3 = AddVertex(v3, uv3);
        AddQuad(i0, i1, i2, i3, subMesh);
    }

    public void AddFaceQuad(Vector3 center, Vector3 size, Vector3 normal, Vector3 up, int subMesh = 0)
    {
        Vector3 right = Vector3.Cross(up, normal).normalized;
        Vector3 actualUp = Vector3.Cross(normal, right).normalized;

        Vector3 halfSize = size * 0.5f;
        Vector3 v0 = center - right * halfSize.x - actualUp * halfSize.y;
        Vector3 v1 = center + right * halfSize.x - actualUp * halfSize.y;
        Vector3 v2 = center + right * halfSize.x + actualUp * halfSize.y;
        Vector3 v3 = center - right * halfSize.x + actualUp * halfSize.y;

        AddQuadWithUVs(v0, v1, v2, v3, Vector2.zero, Vector2.right, Vector2.one, Vector2.up, subMesh);
    }

    public Mesh CreateMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "GeneratedMesh";

        if (vertices.Count > 65535)
        {
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        mesh.vertices = vertices.ToArray();
        mesh.uv = uvs.ToArray();

        mesh.subMeshCount = subMeshCount;
        for (int i = 0; i < subMeshCount; i++)
        {
            if (subMeshTriangles[i].Count > 0)
            {
                mesh.SetTriangles(subMeshTriangles[i].ToArray(), i);
            }
        }

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();

        return mesh;
    }

    public void Clear()
    {
        vertices.Clear();
        uvs.Clear();
        for (int i = 0; i < subMeshTriangles.Count; i++)
        {
            subMeshTriangles[i].Clear();
        }
    }

    public int VertexCount => vertices.Count;
    public int TriangleCount
    {
        get
        {
            int total = 0;
            for (int i = 0; i < subMeshTriangles.Count; i++)
            {
                total += subMeshTriangles[i].Count;
            }
            return total / 3;
        }
    }
}