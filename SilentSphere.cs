using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
    public static class SilentSphere
    {
        public static bool GetRaycast(GameObject Target, Vector3 StartPos, out Vector3 Point)
        {
            Point = Vector3.zero;
            if (Target == null) return false;

            int originalLayer = Target.layer;
            Target.layer = 24;
            SilentComponent sc = Target.GetComponent<SilentComponent>();

            Vector3 targetPos = Target.transform.position;
            Player player = Target.GetComponent<Player>();
            Vector3 aimPoint = targetPos + Vector3.up * 0.5f;

            if (player != null)
            {
                bool isCrouched = false;
                bool isProne = false;

                try
                {
                    if (player.stance != null)
                    {
                        int stance = (int)player.stance.stance;
                        switch (stance)
                        {
                            case 3: // Crouch
                                isCrouched = true;
                                isProne = false;
                                break;
                            case 4: // Prone
                                isCrouched = false;
                                isProne = true;
                                break;
                            case 5: // Standing? Actually 5 is maybe sitting, but code uses 3,4,5
                                isCrouched = false;
                                isProne = false;
                                break;
                        }
                    }
                }
                catch
                {
                    // Fallback: check height
                    Vector3 pos = player.transform.position;
                    float y = player.transform.position.y;
                    if (y < pos.y + 0.8f) isProne = true;
                    else if (y < pos.y + 1.4f) isCrouched = true;
                }

                Vector3 basePos = Target.transform.position;
                if (!isProne)
                {
                    if (!isCrouched)
                        aimPoint = basePos + Vector3.up * 1.8f;
                    else
                        aimPoint = basePos + Vector3.up * 1.2f;
                }
                else
                {
                    aimPoint = basePos + Vector3.up * 0.5f;
                }

                Vector3 forward = player.look.aim.forward;
                Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
                Vector3[] points;

                if (!isProne)
                {
                    if (!isCrouched)
                    {
                        points = new Vector3[]
                        {
                            aimPoint,
                            aimPoint + right * 0.4f,
                            aimPoint - right * 0.4f,
                            aimPoint + forward * 0.3f,
                            aimPoint + Vector3.up * 0.2f,
                            basePos + Vector3.up * 0.8f,
                            basePos + Vector3.up * 1.0f,
                            basePos + Vector3.up * 1.5f,
                            basePos + Vector3.up * 1.6f + right * 0.45f,
                            basePos + Vector3.up * 1.6f - right * 0.45f,
                            basePos + Vector3.up * 1.2f + right * 0.55f,
                            basePos + Vector3.up * 1.2f - right * 0.55f,
                            basePos + Vector3.up * 0.9f + right * 0.6f,
                            basePos + Vector3.up * 0.9f - right * 0.6f,
                            basePos + Vector3.up * 0.7f + right * 0.2f,
                            basePos + Vector3.up * 0.7f - right * 0.2f,
                            basePos + Vector3.up * 0.45f + right * 0.15f,
                            basePos + Vector3.up * 0.45f - right * 0.15f,
                            basePos + Vector3.up * 0.1f + right * 0.15f,
                            basePos + Vector3.up * 0.1f - right * 0.15f
                        };
                    }
                    else
                    {
                        points = new Vector3[]
                        {
                            aimPoint,
                            aimPoint + right * 0.35f,
                            aimPoint - right * 0.35f,
                            aimPoint + forward * 0.3f,
                            aimPoint + Vector3.up * 0.15f,
                            basePos + Vector3.up * 1.0f,
                            basePos + Vector3.up * 1.4f,
                            basePos + Vector3.up * 1.1f,
                            basePos + Vector3.up * 1.2f + right * 0.4f,
                            basePos + Vector3.up * 1.2f - right * 0.4f,
                            basePos + Vector3.up * 0.9f + right * 0.5f,
                            basePos + Vector3.up * 0.9f - right * 0.5f,
                            basePos + Vector3.up * 0.7f + right * 0.55f,
                            basePos + Vector3.up * 0.7f - right * 0.55f,
                            basePos + Vector3.up * 0.4f + right * 0.2f,
                            basePos + Vector3.up * 0.4f - right * 0.2f,
                            basePos + Vector3.up * 0.1f + right * 0.15f,
                            basePos + Vector3.up * 0.1f - right * 0.15f
                        };
                    }
                }
                else
                {
                    points = new Vector3[]
                    {
                        aimPoint,
                        aimPoint + right * 0.3f,
                        aimPoint - right * 0.3f,
                        aimPoint + forward * 0.25f,
                        aimPoint - forward * 0.25f,
                        basePos + Vector3.up * 0.4f,
                        basePos + Vector3.up * 0.6f,
                        basePos + Vector3.up * 0.35f,
                        basePos + Vector3.up * 0.4f + right * 0.5f,
                        basePos + Vector3.up * 0.4f - right * 0.5f,
                        basePos + Vector3.up * 0.3f + right * 0.65f,
                        basePos + Vector3.up * 0.3f - right * 0.65f,
                        basePos + Vector3.up * 0.25f + forward * 0.5f,
                        basePos + Vector3.up * 0.25f - forward * 0.5f,
                        basePos + Vector3.up * 0.15f + forward * 0.7f,
                        basePos + Vector3.up * 0.15f - forward * 0.7f
                    };
                }

                float bestDist = float.MaxValue;
                Vector3 bestPoint = aimPoint;
                Vector3 camPos = Camera.main.transform.position;

                foreach (Vector3 p in points)
                {
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(p);
                    if (screenPos.z > 0f && screenPos.x >= -50f && screenPos.x <= Screen.width + 50 && screenPos.y >= -50f && screenPos.y <= Screen.height + 50)
                    {
                        Vector3 dir = VectorUtilities.Normalize(p - camPos);
                        float distToCam = (float)VectorUtilities.GetDistance(camPos, p);
                        if (!Physics.Raycast(camPos, dir, distToCam, RayMasks.DAMAGE_CLIENT))
                        {
                            Vector3 dirFromStart = VectorUtilities.Normalize(p - StartPos);
                            float distFromStart = (float)VectorUtilities.GetDistance(StartPos, p);
                            if (!Physics.Raycast(StartPos, dirFromStart, distFromStart, RayMasks.DAMAGE_CLIENT) && distFromStart < bestDist)
                            {
                                bestDist = distFromStart;
                                bestPoint = p;
                            }
                        }
                    }
                }

                if (bestDist >= float.MaxValue)
                {
                    // Fallback points
                    Vector3[] fallbackPoints = new Vector3[]
                    {
                        Target.transform.position + Vector3.up * 0.5f,
                        Target.transform.position + Vector3.up * 1f,
                        Target.transform.position + Vector3.up * 0.2f,
                        Target.transform.position + right * 0.7f + Vector3.up * 1f,
                        Target.transform.position - right * 0.7f + Vector3.up * 1f
                    };
                    bool found = false;
                    foreach (Vector3 p in fallbackPoints)
                    {
                        Vector3 dir = VectorUtilities.Normalize(p - StartPos);
                        float dist = (float)VectorUtilities.GetDistance(StartPos, p);
                        if (!Physics.Raycast(StartPos, dir, dist, RayMasks.DAMAGE_CLIENT))
                        {
                            bestPoint = p;
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        Target.layer = originalLayer;
                        return false;
                    }
                }
                aimPoint = bestPoint;
            }

            Target.layer = originalLayer;
            Point = aimPoint;
            return true;
        }

        private static int GetMiddlePoint(int p1, int p2, ref List<Vector3> vertices, ref Dictionary<long, int> cache, float radius)
        {
            bool swap = p1 > p2;
            long a = swap ? p2 : p1;
            long b = swap ? p1 : p2;
            long key = (a << 32) + b;

            if (cache.TryGetValue(key, out int index))
                return index;

            Vector3 v1 = vertices[p1];
            Vector3 v2 = vertices[p2];
            Vector3 mid = new Vector3((v1.x + v2.x) / 2f, (v1.y + v2.y) / 2f, (v1.z + v2.z) / 2f);
            int newIndex = vertices.Count;
            vertices.Add(mid.normalized * radius);
            cache.Add(key, newIndex);
            return newIndex;
        }

        public static GameObject Create(string name, float radius, float recursionLevel)
        {
            GameObject obj = new GameObject(name);
            Mesh mesh = new Mesh { name = name };

            List<Vector3> vertices = new List<Vector3>();
            Dictionary<long, int> cache = new Dictionary<long, int>();
            float t = (1f + Mathf.Sqrt(5f)) / 2f;

            vertices.Add(new Vector3(-1f, t, 0f).normalized * radius);
            vertices.Add(new Vector3(1f, t, 0f).normalized * radius);
            vertices.Add(new Vector3(-1f, -t, 0f).normalized * radius);
            vertices.Add(new Vector3(1f, -t, 0f).normalized * radius);
            vertices.Add(new Vector3(0f, -1f, t).normalized * radius);
            vertices.Add(new Vector3(0f, 1f, t).normalized * radius);
            vertices.Add(new Vector3(0f, -1f, -t).normalized * radius);
            vertices.Add(new Vector3(0f, 1f, -t).normalized * radius);
            vertices.Add(new Vector3(t, 0f, -1f).normalized * radius);
            vertices.Add(new Vector3(t, 0f, 1f).normalized * radius);
            vertices.Add(new Vector3(-t, 0f, -1f).normalized * radius);
            vertices.Add(new Vector3(-t, 0f, 1f).normalized * radius);

            List<TriangleIndices> triangles = new List<TriangleIndices>
            {
                new TriangleIndices(0, 11, 5),
                new TriangleIndices(0, 5, 1),
                new TriangleIndices(0, 1, 7),
                new TriangleIndices(0, 7, 10),
                new TriangleIndices(0, 10, 11),
                new TriangleIndices(1, 5, 9),
                new TriangleIndices(5, 11, 4),
                new TriangleIndices(11, 10, 2),
                new TriangleIndices(10, 7, 6),
                new TriangleIndices(7, 1, 8),
                new TriangleIndices(3, 9, 4),
                new TriangleIndices(3, 4, 2),
                new TriangleIndices(3, 2, 6),
                new TriangleIndices(3, 6, 8),
                new TriangleIndices(3, 8, 9),
                new TriangleIndices(4, 9, 5),
                new TriangleIndices(2, 4, 11),
                new TriangleIndices(6, 2, 10),
                new TriangleIndices(8, 6, 7),
                new TriangleIndices(9, 8, 1)
            };

            int rec = (int)recursionLevel;
            for (int r = 0; r < rec; r++)
            {
                List<TriangleIndices> newTriangles = new List<TriangleIndices>();
                foreach (var tri in triangles)
                {
                    int m12 = GetMiddlePoint(tri.v1, tri.v2, ref vertices, ref cache, radius);
                    int m23 = GetMiddlePoint(tri.v2, tri.v3, ref vertices, ref cache, radius);
                    int m31 = GetMiddlePoint(tri.v3, tri.v1, ref vertices, ref cache, radius);

                    newTriangles.Add(new TriangleIndices(tri.v1, m12, m31));
                    newTriangles.Add(new TriangleIndices(tri.v2, m23, m12));
                    newTriangles.Add(new TriangleIndices(tri.v3, m31, m23));
                    newTriangles.Add(new TriangleIndices(m12, m23, m31));
                }
                triangles = newTriangles;
            }

            mesh.vertices = vertices.ToArray();
            List<int> indices = new List<int>();
            foreach (var tri in triangles)
            {
                indices.Add(tri.v1);
                indices.Add(tri.v2);
                indices.Add(tri.v3);
            }
            mesh.triangles = indices.ToArray();

            Vector3[] verts = mesh.vertices;
            Vector2[] uvs = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 norm = verts[i].normalized;
                float u = (Mathf.Atan2(norm.x, norm.z) + Mathf.PI) / (2f * Mathf.PI);
                float v = (Mathf.Acos(norm.y) + Mathf.PI) / Mathf.PI - 1f;
                uvs[i] = new Vector2(u, v);
            }
            mesh.uv = uvs;

            Vector3[] normals = new Vector3[vertices.Count];
            for (int i = 0; i < normals.Length; i++)
                normals[i] = vertices[i].normalized;
            mesh.normals = normals;

            mesh.RecalculateBounds();
            obj.AddComponent<MeshCollider>().sharedMesh = mesh;
            return obj;
        }

        public struct TriangleIndices
        {
            public int v1, v2, v3;
            public TriangleIndices(int v1, int v2, int v3)
            {
                this.v1 = v1;
                this.v2 = v2;
                this.v3 = v3;
            }
        }
    }
}