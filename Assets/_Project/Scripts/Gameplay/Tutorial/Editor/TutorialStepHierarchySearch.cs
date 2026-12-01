using System;
using System.Collections.Generic;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace.Editor
{
    public static class TutorialStepHierarchySearch
    {
        public static TutorialStep[] FindChildrenSteps(Transform root)
        {
            if (root == null)
                throw new ArgumentNullException(nameof(root));

            TutorialStep[] allSteps = root.GetComponentsInChildren<TutorialStep>(true);
            List<TutorialStep> result = new(allSteps.Length);

            foreach (TutorialStep candidate in allSteps)
            {
                if (candidate.transform == root)
                    continue;

                if (IsNestedInsideAnotherStep(candidate, allSteps, root))
                    continue;

                result.Add(candidate);
            }

            return result.ToArray();
        }

        private static bool IsNestedInsideAnotherStep(
            TutorialStep candidate,
            TutorialStep[] allSteps,
            Transform root)
        {
            foreach (TutorialStep other in allSteps)
            {
                if (other == candidate)
                    continue;

                if (other.transform == root)
                    continue;

                if (candidate.transform.IsChildOf(other.transform))
                    return true;
            }

            return false;
        }
    }
}