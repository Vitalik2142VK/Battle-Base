using UnityEditor;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace.Editor
{
    [CustomEditor(typeof(Tutorial))]
    public class TutorialEditor : UnityEditor.Editor
    {
        private const string BuildHierarchyButtonLabel = "Build Hierarchy";

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();

            if (GUILayout.Button(BuildHierarchyButtonLabel))
                BuildHierarchy();
        }

        private void BuildHierarchy()
        {
            Tutorial tutorial = (Tutorial)target;
            TutorialHierarchyBuilder.BuildAll(tutorial);
        }
    }
}