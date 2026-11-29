using BattleBase.Localization;
using BattleBase.Utils.Constants;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    [CreateAssetMenu(
        fileName = nameof(TutorialItemConfig),
        menuName = AssetMenuPaths.ScriptableObjects + nameof(TutorialItemConfig))]
    public class TutorialItemConfig : ScriptableObject
    {
        [SerializeField] private LanguageTextsSet _texts;
        [SerializeField] private float _circleSizeMultiplier = 1f;

        public ILanguageTextsSet Texts => _texts;

        public float CircleSizeMultiplier => _circleSizeMultiplier;
    }
}