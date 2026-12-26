using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
//AI KOD

public static class EnemyGuardTPose
{
    [MenuItem("Tools/FPS/Set EnemyGuard T-Pose")]
    private static void ApplyPose()
    {
        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (EditorApplication.isPlayingOrWillChangePlaymode || stage == null ||
            stage.assetPath != "Assets/Prefabs/EnemyGuard.prefab")
        {
            Debug.LogWarning("Mimo Play Mode otvor Assets/Prefabs/EnemyGuard.prefab.");
            return;
        }

        GameObject root = stage.prefabContentsRoot;
        Animator animator = root.GetComponentInChildren<Animator>(true);
        if (animator == null || animator.avatar == null ||
            !animator.avatar.isValid || !animator.avatar.isHuman)
        {
            Debug.LogError("Na Visual chýba platný humanoidný Avatar.", root);
            return;
        }

        Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        if (hips == null || hips == animator.transform)
        {
            Debug.LogError("Nenašla sa samostatná kosť Hips.", root);
            return;
        }

        SkeletonBone[] pose = animator.avatar.humanDescription.skeleton;
        if (pose == null || pose.Length == 0)
        {
            Debug.LogError("Avatar neposkytol referenčnú pózu.", root);
            return;
        }

        var reference = new Dictionary<string, SkeletonBone>();
        foreach (SkeletonBone bone in pose)
        {
            reference[bone.name] = bone;
        }

        // Pred úpravou skontroluj, že póza patrí ku kostre tejto postavy.
        for (int i = 0; i < (int)HumanBodyBones.LastBone; i++)
        {
            Transform bone = animator.GetBoneTransform((HumanBodyBones)i);
            if (bone != null && !reference.ContainsKey(bone.name))
            {
                Debug.LogError("V referenčnej póze chýba kosť " + bone.name, bone);
                return;
            }
        }

        int changed = 0;
        foreach (Transform bone in hips.GetComponentsInChildren<Transform>(true))
        {
            if (!reference.TryGetValue(bone.name, out SkeletonBone rest))
            {
                continue;
            }

            Undo.RecordObject(bone, "Set EnemyGuard T-Pose");
            bone.localPosition = rest.position;
            bone.localRotation = rest.rotation;
            if (PrefabUtility.IsPartOfPrefabInstance(bone))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(bone);
            }
            changed++;
        }

        EditorSceneManager.MarkSceneDirty(stage.scene);
        SceneView.RepaintAll();
        Debug.Log("EnemyGuard: nastavená póza pre " + changed +
                  " kostí. Pred vytvorením ragdollu skontroluj polohu rúk v Scene.", root);
    }
}
