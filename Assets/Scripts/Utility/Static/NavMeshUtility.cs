using UnityEngine;
using UnityEngine.AI;

public static class NavMeshUtility
{
    public static bool TryGetClosestPointOnNavMesh(
        Vector3 point,
        float maxDistance,
        out Vector3 result,
        int areaMask = NavMesh.AllAreas)
    {
        if (NavMesh.SamplePosition(point, out NavMeshHit hit, maxDistance, areaMask))
        {
            result = hit.position;
            return true;
        }

        result = default;
        return false;
    }

    public static bool TryGetClosestPointOnNavMesh(
        Vector3 point,
        float maxDistance,
        int agentTypeId,
        int areaMask,
        out NavMeshHit hit)
    {
        var filter = new NavMeshQueryFilter
        {
            agentTypeID = agentTypeId,
            areaMask = areaMask
        };

        return NavMesh.SamplePosition(point, out hit, maxDistance, filter);
    }
}
