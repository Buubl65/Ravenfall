using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneMeshColliders
{
    private const string MenuPath = "Tools/Ravenfall/Add Mesh Colliders to Active Scene";

    [MenuItem(MenuPath, true)]
    private static bool CanAddColliders()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode
            && PrefabStageUtility.GetCurrentPrefabStage() == null;
    }

    [MenuItem(MenuPath)]
    private static void AddColliders()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
            return;

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Add scene mesh colliders");
        int added = 0;
        int existing = 0;
        int dynamicBodies = 0;

        try
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (filter.sharedMesh == null)
                        continue;

                    // Preserve existing solid colliders; triggers still need a solid surface.
                    bool hasSolidCollider = false;
                    foreach (var collider in filter.GetComponents<Collider>())
                    {
                        if (collider.enabled && !collider.isTrigger)
                        {
                            hasSolidCollider = true;
                            break;
                        }
                    }

                    if (hasSolidCollider)
                    {
                        existing++;
                        continue;
                    }

                    // Concave mesh colliders cannot be used on dynamic rigidbodies.
                    var body = filter.GetComponentInParent<Rigidbody>(true);
                    if (body != null && !body.isKinematic)
                    {
                        dynamicBodies++;
                        continue;
                    }

                    var meshCollider = Undo.AddComponent<MeshCollider>(filter.gameObject);
                    Undo.RecordObject(meshCollider, "Assign collider mesh");
                    meshCollider.sharedMesh = filter.sharedMesh;
                    meshCollider.convex = false;
                    meshCollider.isTrigger = false;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(meshCollider);
                    added++;
                }
            }

            if (added > 0)
                EditorSceneManager.MarkSceneDirty(scene);
        }
        finally
        {
            Undo.CollapseUndoOperations(undoGroup);
        }

        string result = $"Scene: {scene.name}\nAdded Mesh Colliders: {added}\n"
            + $"Already have solid colliders: {existing}\n"
            + $"Skipped dynamic Rigidbody objects: {dynamicBodies}\n\n"
            + "Includes inactive objects and prefab children. Save the scene to keep changes. "
            + "Undo with Ctrl+Z.";
        Debug.Log(result);
        EditorUtility.DisplayDialog("Scene Mesh Colliders", result, "OK");
    }
}
