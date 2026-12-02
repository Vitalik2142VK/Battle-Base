using BattleBase.DI;
using BattleBase.Gameplay.Map;
using BattleBase.SceneLoadingService;
using BattleBase.Utils.Constants;
using System;
using VContainer;

namespace BattleBase.Commands
{
    public sealed class CommandLoadGameDependsLevelIndex : CommandBase, IInjectable
    {
        private ISceneLoader _sceneLoader;
        private ISelectedTerritory _selectedTerritory;

        [Inject]
        public void Construct(ISceneLoader sceneLoader, ISelectedTerritory selectedTerritory)
        {
            _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            _selectedTerritory = selectedTerritory ?? throw new ArgumentNullException(nameof(selectedTerritory));
        }

        public override void Execute()
        {
            if (_selectedTerritory.SelectedTerritoryIndex != 0)
                _sceneLoader.Load(SceneNames.Game);
            else
                _sceneLoader.Load(SceneNames.Tutorial);
        }
    }
}