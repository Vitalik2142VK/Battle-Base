using System;
using BattleBase.SaveService;
using BattleBase.SceneLoadingService;
using BattleBase.Utils.Constants;
using VContainer;

namespace BattleBase.EntryPoints
{
    public class Bootstrap : EntryPointBase
    {
        private const int NotStartedStagesCount = 0;
        private const int GameStageCompletedCount = 1;
        private const int MenuStageCompletedCount = 2;

        private ISceneLoader _sceneLoader;
        private ISaver _saver;

        [Inject]
        public void Construct(ISceneLoader sceneLoader, ISaver saver)
        {
            _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            _saver = saver ?? throw new ArgumentNullException(nameof(saver));
        }

        private void OnEnable()
        {
            _saver.SdkDataEnabled += OnSavesLoaded;

            if (_saver.IsSdkDataEnabled)
                OnSavesLoaded();
        }

        private void OnDisable() =>
            _saver.SdkDataEnabled -= OnSavesLoaded;

        private void OnSavesLoaded()
        {
            int completedStagesCount = _saver.TutorialData.CompletedStagesCount;

            // todo : load tutorial stage 2 scene SceneNames.TutorialMenu
            string sceneName = completedStagesCount switch
            {
                NotStartedStagesCount => SceneNames.Tutorial,
                GameStageCompletedCount => SceneNames.Menu,
                MenuStageCompletedCount => SceneNames.Map,
                _ => SceneNames.Menu
            };

            _sceneLoader.Load(sceneName);
        }
    }
}