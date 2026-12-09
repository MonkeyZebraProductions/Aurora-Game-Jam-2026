using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// The sticky note under the calendar monitor was built in Blender as a bare quad
// with no UV map, then joined into "Calendar monitor | frame". In the FBX its
// vertices all share one UV point, so any Base Map shows as a single flat color.
// This postprocessor gives the note submesh a proper 0..1 UV square on every
// import of the Control Desk FBX: texture top = taped edge, readable from the front.
public class StickyNoteUVPostprocessor : AssetPostprocessor
{
    const string ModelName = "Aurora Manager - Control Desk";
    const string NoteMaterialKey = "butter yellow paper";
    const string TapeMaterialKey = "ivory tape";
    const string FrameMeshName = "Calendar monitor | frame";
    const int FallbackNoteSubmesh = 6, FallbackTapeSubmesh = 7;

    public override uint GetVersion() => 1;

    void OnPostprocessModel(GameObject root)
    {
        if (!assetPath.Contains(ModelName)) return;
        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
        {
            var mesh = mf.sharedMesh;
            if (mesh == null) continue;
            var mr = mf.GetComponent<MeshRenderer>();
            var mats = mr != null ? mr.sharedMaterials : new Material[0];

            int note = FindSubmesh(mats, NoteMaterialKey);
            int tape = FindSubmesh(mats, TapeMaterialKey);
            if (note < 0 && mf.name == FrameMeshName && mesh.subMeshCount > FallbackNoteSubmesh)
            {
                note = FallbackNoteSubmesh;
                tape = mesh.subMeshCount > FallbackTapeSubmesh ? FallbackTapeSubmesh : -1;
            }
            if (note < 0 || note >= mesh.subMeshCount) continue;
            ApplyNoteUVs(mesh, note, tape);
        }
    }

    static int FindSubmesh(Material[] mats, string key)
    {
        for (int i = 0; i < mats.Length; i++)
            if (mats[i] != null && mats[i].name.ToLowerInvariant().Contains(key)) return i;
        return -1;
    }

    static HashSet<int> SubmeshVerts(Mesh mesh, int sub)
    {
        var set = new HashSet<int>();
        foreach (var i in mesh.GetTriangles(sub)) set.Add(i);
        return set;
    }

    static Vector3 Centroid(Vector3[] v, HashSet<int> ids)
    {
        var c = Vector3.zero;
        foreach (var i in ids) c += v[i];
        return ids.Count > 0 ? c / ids.Count : c;
    }

    static void ApplyNoteUVs(Mesh mesh, int note, int tape)
    {
        var verts = mesh.vertices;
        var noteIds = SubmeshVerts(mesh, note);
        if (noteIds.Count < 3) return;

        // Front-facing normal of the note (Unity winding: cross(b-a, c-a) faces the viewer).
        var tris = mesh.GetTriangles(note);
        var n = Vector3.zero;
        for (int t = 0; t < tris.Length; t += 3)
            n += Vector3.Cross(verts[tris[t + 1]] - verts[tris[t]], verts[tris[t + 2]] - verts[tris[t]]);
        n.Normalize();

        // "Up" on the paper points toward the masking tape (the glued edge).
        var center = Centroid(verts, noteIds);
        Vector3 up;
        if (tape >= 0 && tape < mesh.subMeshCount)
            up = Centroid(verts, SubmeshVerts(mesh, tape)) - center;
        else
            up = Vector3.up;
        up = Vector3.ProjectOnPlane(up, n);
        if (up.sqrMagnitude < 1e-8f) up = Vector3.ProjectOnPlane(Vector3.forward, n);
        up.Normalize();
        // Viewer looks along -n; screen-right = up x forward.
        var right = Vector3.Cross(up, -n).normalized;

        float uMin = float.MaxValue, uMax = float.MinValue, vMin = float.MaxValue, vMax = float.MinValue;
        foreach (var i in noteIds)
        {
            var p = verts[i] - center;
            float u = Vector3.Dot(p, right), v = Vector3.Dot(p, up);
            uMin = Mathf.Min(uMin, u); uMax = Mathf.Max(uMax, u);
            vMin = Mathf.Min(vMin, v); vMax = Mathf.Max(vMax, v);
        }

        var uvs = new List<Vector2>();
        mesh.GetUVs(0, uvs);
        if (uvs.Count != verts.Length) { uvs.Clear(); for (int i = 0; i < verts.Length; i++) uvs.Add(Vector2.zero); }
        foreach (var i in noteIds)
        {
            var p = verts[i] - center;
            uvs[i] = new Vector2(
                Mathf.InverseLerp(uMin, uMax, Vector3.Dot(p, right)),
                Mathf.InverseLerp(vMin, vMax, Vector3.Dot(p, up)));
        }
        mesh.SetUVs(0, uvs);
        Debug.Log($"[StickyNoteUV] Generated UVs for sticky note ({noteIds.Count} verts) on mesh '{mesh.name}', submesh {note}.");
    }
}
