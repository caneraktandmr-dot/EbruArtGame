using UnityEngine;

namespace EbruArtGame.Features
{
    /// <summary>
    /// Lightweight 3D water-surface mesh with animated waves and recalculated normals.
    /// This is a rendering upgrade, not a DOTS/ECS fluid solver.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class WaterSurface3D : MonoBehaviour
    {
        [Min(4)] public int widthSegments = 32;
        [Min(4)] public int heightSegments = 32;
        [Min(0.1f)] public float size = 10f;
        [Min(0f)] public float waveHeight = 0.06f;
        [Min(0f)] public float waveSpeed = 1f;

        private Mesh surfaceMesh;
        private Vector3[] restPositions;

        private void Awake()
        {
            MeshFilter filter = GetComponent<MeshFilter>();
            surfaceMesh = new Mesh { name = "Ebru Water Surface" };
            filter.mesh = surfaceMesh;
            BuildMesh();
        }

        private void Update()
        {
            if (surfaceMesh == null || restPositions == null || waveHeight <= 0f) return;
            Vector3[] vertices = surfaceMesh.vertices;
            float time = Time.time * waveSpeed;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 rest = restPositions[i];
                vertices[i] = new Vector3(
                    rest.x,
                    Mathf.Sin(rest.x * 1.7f + time) * Mathf.Cos(rest.z * 1.3f + time * 0.7f) * waveHeight,
                    rest.z
                );
            }
            surfaceMesh.vertices = vertices;
            surfaceMesh.RecalculateNormals();
            surfaceMesh.RecalculateBounds();
        }

        private void BuildMesh()
        {
            int columns = widthSegments + 1;
            int rows = heightSegments + 1;
            Vector3[] vertices = new Vector3[columns * rows];
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    vertices[y * columns + x] = new Vector3(
                        (float)x / widthSegments * size - size * 0.5f,
                        0f,
                        (float)y / heightSegments * size - size * 0.5f
                    );
                }
            }

            int[] triangles = new int[widthSegments * heightSegments * 6];
            int cursor = 0;
            for (int y = 0; y < heightSegments; y++)
            {
                for (int x = 0; x < widthSegments; x++)
                {
                    int topLeft = y * columns + x;
                    int topRight = topLeft + 1;
                    int bottomLeft = topLeft + columns;
                    int bottomRight = bottomLeft + 1;
                    triangles[cursor++] = topLeft;
                    triangles[cursor++] = bottomLeft;
                    triangles[cursor++] = topRight;
                    triangles[cursor++] = topRight;
                    triangles[cursor++] = bottomLeft;
                    triangles[cursor++] = bottomRight;
                }
            }

            restPositions = vertices;
            surfaceMesh.Clear();
            surfaceMesh.vertices = vertices;
            surfaceMesh.triangles = triangles;
            surfaceMesh.RecalculateNormals();
            surfaceMesh.RecalculateBounds();
        }

        private void OnDestroy()
        {
            if (surfaceMesh != null) Destroy(surfaceMesh);
        }
    }
}
