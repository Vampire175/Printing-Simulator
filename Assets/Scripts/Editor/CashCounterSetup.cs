using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VampireStudios.Systems;
using VampireStudios.Systems.Shop;
using VampireStudios.Systems.Worker;

// One-click setup: Tools > Vampire Studios > Set Up Worker Cash Counter
namespace VampireStudios.Editor{
public static class CashCounterSetup
{
    [MenuItem("Tools/Vampire Studios/Set Up Worker Cash Counter")]
    private static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var roots = scene.GetRootGameObjects();

        if (Find<ShopExpansion>(roots)) { Say("Already set up in this scene."); return; }

        var currency = Find<CurrencySystem>(roots);
        if (!currency) { Say("Open MainScene first."); return; }

        GameObject prefab = null;
        foreach (string guid in AssetDatabase.FindAssets("Cash_Counter t:Prefab"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path) == "Cash_Counter")
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        if (!prefab) { Say("Cash_Counter.prefab was not found."); return; }

        var box = prefab.GetComponentInChildren<WaitingBox>(true);
        if (!box || !box.assignedWorker || !box.assignedWorker.GetComponentInChildren<Printer>(true))
        {
            Say("This is still the old prefab. Replace it with the fixed one first.");
            return;
        }

        var counter = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        counter.name = "Cash Counter 2 (Worker)";
        counter.SetActive(false);
        Undo.RegisterCreatedObjectUndo(counter, "Add worker counter");

        var shop = Undo.AddComponent<ShopExpansion>(currency.gameObject);
        var so = new SerializedObject(shop);
        so.FindProperty("workerCounter").objectReferenceValue = counter;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = counter;
        Say("Done. Check the counter's position, rebake the NavMesh, then save the scene (see the guide).");
    }

    private static void Say(string message) => EditorUtility.DisplayDialog("Cash Counter", message, "OK");

    private static T Find<T>(GameObject[] roots) where T : Component
    {
        foreach (var root in roots)
        {
            var found = root.GetComponentInChildren<T>(true);
            if (found) return found;
        }
        return null;
    }
}
}