using UnityEngine;

public static class TransformExtensions
{
    public static void ApplyTransformState(this Transform transform, TransformState transformState, bool local = false)
    {
        if (!local)
        {
            transform.position = transformState.position;
            transform.eulerAngles = transformState.eulerAngles;
        }
        else
        {
            transform.localPosition = transformState.position;
            transform.localEulerAngles = transformState.eulerAngles;
        }
        transform.localScale = transformState.scale;
    }

    public static bool TryGetMesh(this Transform transform, out Mesh mesh, out Vector3 size, uint nestedLevelsToCheck = 1)
    {
        if (TryGetMeshRecursive(transform, out mesh, out size, 0, nestedLevelsToCheck)) return true;
            
        return false;
    }

    private static bool TryGetMeshRecursive(this Transform transform, out Mesh mesh, out Vector3 size, uint currentNestedLevel, uint nestedLevelsToCheck)
    {
        mesh = null;
        size = Vector3.zero;
        if (transform == null) return false;

        if (transform.TryGetComponent(out MeshFilter meshFilter) && meshFilter.sharedMesh != null)
        {
            mesh = meshFilter.sharedMesh;
            size = transform.localScale;
            return true;
        }
        else if (currentNestedLevel + 1 <= nestedLevelsToCheck)
        {
            foreach (Transform child in transform)
            {
                if (!child.TryGetMeshRecursive(out Mesh childMesh, out Vector3 childSize, currentNestedLevel + 1, nestedLevelsToCheck)) continue;
                mesh = childMesh;
                size = childSize;
                return true;
            }
        }

        return false;
    }
}
