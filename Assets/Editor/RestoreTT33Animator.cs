#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RestoreTT33Animator
{
    private const string Folder = "Assets/Weapons/TT33";
    private const string Output = Folder + "/Animations/PistolAnimator_Recovered.controller";

    [MenuItem("Tools/FPS/Restore TT33 Animator")]
    private static void Restore()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Najprv ukonči Play Mode.");
            return;
        }

        GameObject gun = Selection.activeGameObject;
        if (gun == null || !gun.scene.IsValid() || EditorUtility.IsPersistent(gun)
            || PrefabStageUtility.GetCurrentPrefabStage() != null
            || gun.GetComponent<Pistol>() == null || gun.GetComponent<Animator>() == null)
        {
            Debug.LogError("V Hierarchy vyber TT33 s komponentmi Pistol a Animator v otvorenej scéne.");
            return;
        }

        Animator animator = gun.GetComponent<Animator>();
        if (AssetDatabase.GetAssetPath(animator.runtimeAnimatorController) == Output)
        {
            Debug.LogWarning("TT33 už používa obnovený controller.", animator);
            return;
        }

        // Skontroluj všetky klipy skôr, než vytvoríš nový súbor.
        string[] names = { "Idle", "Fire", "Aim_In", "Aim_Idle", "Aim_Fire", "Aim_Out" };
        var clips = new Dictionary<string, AnimationClip>();
        foreach (string name in names)
        {
            AnimationClip clip = FindClip(name);
            if (clip == null)
            {
                return;
            }

            clips.Add(name, clip);
        }

        if (!AssetDatabase.IsValidFolder(Folder + "/Animations"))
        {
            AssetDatabase.CreateFolder(Folder, "Animations");
        }

        string path = AssetDatabase.GenerateUniqueAssetPath(Output);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        if (controller == null || controller.layers.Length == 0)
        {
            Debug.LogError("Nepodarilo sa vytvoriť controller v " + path);
            return;
        }

        AnimatorStateMachine graph = controller.layers[0].stateMachine;
        graph.anyStatePosition = new Vector3(30, 20, 0);
        graph.entryPosition = new Vector3(30, 110, 0);
        graph.exitPosition = new Vector3(830, 110, 0);

        AnimatorState idle = AddState(graph, "Idle", clips, 340, 230);
        AnimatorState fire = AddState(graph, "Fire", clips, 570, 110);
        AnimatorState aimOut = AddState(graph, "Aim_Out", clips, 230, 110);
        AnimatorState aimIn = AddState(graph, "Aim_In", clips, 230, 360);
        AnimatorState aimFire = AddState(graph, "Aim_Fire", clips, 570, 360);
        AnimatorState aimIdle = AddState(graph, "Aim_Idle", clips, 340, 480);

        graph.defaultState = idle;
        // Začiatok akcií riadi Pistol.HandleInput. Tu nastavíme iba návraty.
        AddReturn(fire, idle);
        AddReturn(aimOut, idle);
        AddReturn(aimIn, aimIdle);
        AddReturn(aimFire, aimIdle);

        EditorUtility.SetDirty(graph);
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssetIfDirty(controller);

        Undo.RecordObject(animator, "Restore TT33 Animator");
        animator.runtimeAnimatorController = controller;
        if (PrefabUtility.IsPartOfPrefabInstance(animator))
        {
            PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
        }

        EditorSceneManager.MarkSceneDirty(gun.scene);
        EditorGUIUtility.PingObject(controller);
        Debug.Log("TT33 má nový controller so 6 stavmi a 4 prechodmi. Ulož scénu cez Ctrl+S. " + path, controller);
    }

    private static AnimationClip FindClip(string name)
    {
        string path = Folder + "/FBX/TT33@" + name + ".fbx";
        AnimationClip result = null;

        // Vnútorný názov klipu môže byť aj Scene. Rozhoduje súbor FBX.
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            AnimationClip clip = asset as AnimationClip;
            if (clip == null || clip.name.StartsWith("__preview__"))
            {
                continue;
            }

            if (result != null)
            {
                Debug.LogError("V súbore je viac animačných klipov. Skontroluj " + path);
                return null;
            }

            result = clip;
        }

        if (result == null || result.length <= 0f || result.legacy)
        {
            Debug.LogError("Chýba platný klip. Skontroluj Import Animation a Generic rig v " + path);
            return null;
        }

        bool shouldLoop = name == "Idle" || name == "Aim_Idle";
        if (result.isLooping != shouldLoop)
        {
            Debug.LogWarning("Skontroluj Loop Time v " + path + ". Zapni ho iba pre Idle a Aim_Idle.", result);
        }

        return result;
    }

    private static AnimatorState AddState(
        AnimatorStateMachine graph, string name, Dictionary<string, AnimationClip> clips, int x, int y)
    {
        AnimatorState state = graph.AddState(name, new Vector3(x, y, 0));
        state.motion = clips[name];
        EditorUtility.SetDirty(state);
        return state;
    }

    private static void AddReturn(AnimatorState source, AnimatorState destination)
    {
        AnimatorStateTransition transition = source.AddTransition(destination);
        transition.hasExitTime = true;
        transition.exitTime = 1f;
        transition.hasFixedDuration = true;
        transition.duration = 0.05f;
        transition.offset = 0f;
        EditorUtility.SetDirty(transition);
        EditorUtility.SetDirty(source);
    }
}
#endif
