using UnityEditor;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace.Editor
{
    public static class TutorialHierarchyBuilder
    {
        private const string StepsPropertyName = "_steps";
        private const string StepsArrayElementType = "PPtr<$TutorialStep>";

        public static void BuildAll(MonoBehaviour root)
        {
            if (root == null)
                return;

            TutorialStep[] children =
                TutorialStepHierarchySearch.FindChildrenSteps(root.transform);

            TryAssignSteps(root, children);

            foreach (TutorialStep child in children)
                BuildAll(child);
        }

        private static void TryAssignSteps(MonoBehaviour owner, TutorialStep[] children)
        {
            SerializedObject serializedOwner = new(owner);
            SerializedProperty stepsProperty = serializedOwner.FindProperty(StepsPropertyName);

            if (stepsProperty == null)
                return;

            if (stepsProperty.isArray == false)
                return;

            if (stepsProperty.arrayElementType != StepsArrayElementType)
                return;

            stepsProperty.arraySize = children.Length;

            for (int i = 0; i < children.Length; i++)
                stepsProperty.GetArrayElementAtIndex(i).objectReferenceValue = children[i];

            serializedOwner.ApplyModifiedProperties();
        }
    }
}