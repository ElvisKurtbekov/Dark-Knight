using NavMeshPlus.Components;
using NavMeshPlus.Extensions;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshSurfaceManagement : MonoBehaviour
{
    public static NavMeshSurfaceManagement Instance { get; private set; }

    private NavMeshSurface surface;
    private CollectSourcesCache2d cache;
    private AsyncOperation update;
    private NavMeshData runtimeData;
    private bool dirty;

    private void Awake()
    {
        Instance = this;
        surface = GetComponent<NavMeshSurface>();
        surface.hideEditorLogs = true;
        cache = gameObject.AddComponent<CollectSourcesCache2d>();
    }

    private void Start()
    {
        // Collect the static tilemap once. Keep the scene's baked asset untouched.
        var baked = surface.navMeshData;
        surface.BuildNavMesh();
        if (surface.navMeshData != baked) runtimeData = surface.navMeshData;
    }

    public void RemoveObstacle(NavMeshModifierVolume volume)
    {
        // NavMeshPlus stores modifier boxes without a component reference.
        var center = volume.transform.TransformPoint(volume.center);
        var scale = volume.transform.lossyScale;
        var size = Vector3.Scale(volume.size, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
        var sources = cache.Cache;
        for (int i = sources.Count - 1; i >= 0; i--)
        {
            var box = sources[i];
            if (box.shape != NavMeshBuildSourceShape.ModifierBox || box.area != volume.area ||
                box.size != size || (Vector3)box.transform.GetColumn(3) != center) continue;
            sources.RemoveAt(i);
            dirty = true;
            return;
        }
    }

    private void LateUpdate()
    {
        // Batch all hits and keep requests arriving during an update for the next one.
        if (!dirty || runtimeData == null || (update != null && !update.isDone)) return;
        dirty = false;
        update = cache.UpdateNavMesh(runtimeData);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (runtimeData == null) return;
        if (update != null && !update.isDone) NavMeshBuilder.Cancel(runtimeData);
        Destroy(runtimeData);
    }
}
